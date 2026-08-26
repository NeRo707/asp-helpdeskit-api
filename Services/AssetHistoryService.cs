using System.Text.Json;
using System.Text.Json.Serialization;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskIT.Api.Services;

public class AssetHistoryService {
  private readonly AppDbContext _context;

  public AssetHistoryService(AppDbContext context) {
    _context = context;
  }

  public async Task<IEnumerable<AssetHistoryDto>?> GetComputerHistoryAsync(string computerId) {
    if (!await _context.Computers.AnyAsync(c => c.Id == computerId))
      return null;

    var peripheralIds = await _context.Peripherals
      .Where(p => p.ComputerId == computerId)
      .Select(p => p.Id)
      .ToListAsync();

    var history = await _context.AssetHistories
      .Where(h =>
        ((h.EntityType == EntityType.COMPUTER && h.EntityId == computerId) ||
         h.EntityType == EntityType.PERIPHERAL) &&
        h.Action != "BASELINE_IMPORTED")
      .Include(h => h.ChangedBy)
      .OrderByDescending(h => h.ChangedAt)
      .ToListAsync();

    return history
      .Where(h => HistoryBelongsToComputer(h, computerId, peripheralIds))
      .Select(ToDto)
      .ToList();
  }

  public async Task<AssetHistoryDto?> AddManualHistoryAsync(string computerId, CreateManualHistoryDto dto,
    string changedById) {
    if (!await _context.Computers.AnyAsync(c => c.Id == computerId))
      return null;

    var snapshot = JsonSerializer.SerializeToDocument(new { note = dto.Note });
    var previousSnapshot = await GetPreviousSnapshotAsync(computerId, EntityType.COMPUTER);

    var history = new AssetHistory {
      EntityId = computerId,
      EntityType = EntityType.COMPUTER,
      Action = dto.Action,
      Snapshot = snapshot,
      Diff = ComputeDiff(previousSnapshot, snapshot),
      ChangedById = changedById,
    };

    _context.AssetHistories.Add(history);
    await _context.SaveChangesAsync();

    return await GetHistoryEntryAsync(history.Id);
  }

  public async Task<int?> DeleteHistoryEntriesAsync(string computerId, IEnumerable<string> ids) {
    if (!await _context.Computers.AnyAsync(c => c.Id == computerId))
      return null;

    var peripheralIds = await _context.Peripherals
      .Where(p => p.ComputerId == computerId)
      .Select(p => p.Id)
      .ToListAsync();

    var entries = (await _context.AssetHistories
        .Where(h => ids.Contains(h.Id))
        .ToListAsync())
      .Where(h => HistoryBelongsToComputer(h, computerId, peripheralIds))
      .ToList();

    _context.AssetHistories.RemoveRange(entries);
    await _context.SaveChangesAsync();
    return entries.Count;
  }

  public async Task LogActionAsync<TEntity>(TEntity entity, EntityType type, string action, string changedById, JsonDocument? previousSnapshot = null)
    where TEntity : class {

    var snapshotDoc = CreateSnapshot(entity);

    // Get the Id property value via reflection for simplicity
    var idProperty = entity.GetType().GetProperty("Id");
    var entityId = idProperty?.GetValue(entity)?.ToString() ?? string.Empty;

    // Use passed previousSnapshot if provided, else fall back to DB lookup
    var finalPreviousSnapshot = previousSnapshot ?? await GetPreviousSnapshotAsync(entityId, type);

    var history = new AssetHistory {
      EntityId = entityId,
      EntityType = type,
      Action = action,
      Snapshot = snapshotDoc,
      Diff = ComputeDiff(finalPreviousSnapshot, snapshotDoc),
      ChangedById = changedById,
      ChangedAt = DateTime.UtcNow
    };

    _context.AssetHistories.Add(history);
    await _context.SaveChangesAsync();
  }

  public JsonDocument CreateSnapshot<TEntity>(TEntity entity) where TEntity : class {
    var options = new JsonSerializerOptions {
      ReferenceHandler = ReferenceHandler.IgnoreCycles,
      WriteIndented = false
    };
    options.Converters.Add(new JsonStringEnumConverter());

    var snapshotJson = JsonSerializer.Serialize(entity, options);
    return StripNavigationProperties(JsonDocument.Parse(snapshotJson));
  }

  // Known EF navigation property names to always exclude from snapshots.
  // These are relation objects/collections — the FK scalar (e.g. ComputerId) is kept instead.
  private static readonly HashSet<string> _navPropertyNames = new(StringComparer.OrdinalIgnoreCase) {
    "Room", "Computer", "Owner", "Building", "Tickets", "Peripherals",
    "ChangedBy", "ReportedBy", "AssignedTo", "NetworkDevices", "Computers", "Rooms",
  };

  // System timestamp fields that change on every mutation — excluded from diffs to reduce noise.
  private static readonly HashSet<string> _diffExcludedFields = new(StringComparer.OrdinalIgnoreCase) {
    "UpdatedAt", "CreatedAt",
  };

  private static JsonDocument StripNavigationProperties(JsonDocument source) {
    if (source.RootElement.ValueKind != JsonValueKind.Object)
      return source;

    var scalars = source.RootElement.EnumerateObject()
      .Where(p =>
        !_navPropertyNames.Contains(p.Name) &&
        p.Value.ValueKind is not JsonValueKind.Object and not JsonValueKind.Array)
      .ToDictionary(p => p.Name, p => p.Value);

    return JsonDocument.Parse(JsonSerializer.Serialize(scalars));
  }

  private async Task<JsonDocument?> GetPreviousSnapshotAsync(string entityId, EntityType type) {
    var previous = await _context.AssetHistories
      .Where(h => h.EntityId == entityId && h.EntityType == type)
      .OrderByDescending(h => h.ChangedAt)
      .ThenByDescending(h => h.Id)
      .FirstOrDefaultAsync();
    return previous?.Snapshot;
  }

  private static JsonDocument? ComputeDiff(JsonDocument? previous, JsonDocument current) {
    if (current.RootElement.ValueKind != JsonValueKind.Object)
      return null;

    // No previous snapshot (entity predates logging) — treat all fields as newly recorded.
    if (previous == null || previous.RootElement.ValueKind != JsonValueKind.Object) {
      var initial = current.RootElement.EnumerateObject()
        .ToDictionary(
          p => p.Name,
          p => (object)new { old = (JsonElement?)null, @new = p.Value });
      return JsonDocument.Parse(JsonSerializer.Serialize(initial));
    }

    var previousProps = previous.RootElement.EnumerateObject()
      .ToDictionary(p => p.Name, p => p.Value);

    var changes = new Dictionary<string, object>();

    foreach (var prop in current.RootElement.EnumerateObject()) {
      // Skip system metadata fields that always change and add no signal to the diff
      if (_diffExcludedFields.Contains(prop.Name)) continue;

      var hasPrevious = previousProps.TryGetValue(prop.Name, out var previousValue);
      if (!hasPrevious || previousValue.GetRawText() != prop.Value.GetRawText()) {
        changes[prop.Name] = new {
          old = hasPrevious ? (JsonElement?)previousValue : null,
          @new = prop.Value,
        };
      }
    }

    return changes.Count == 0 ? null : JsonDocument.Parse(JsonSerializer.Serialize(changes));
  }

  private async Task<AssetHistoryDto> GetHistoryEntryAsync(string id) {
    var entry = await _context.AssetHistories
      .Include(h => h.ChangedBy)
      .SingleAsync(h => h.Id == id);
    return ToDto(entry);
  }

  private static AssetHistoryDto ToDto(AssetHistory h) {
    return new AssetHistoryDto {
      Id = h.Id,
      EntityId = h.EntityId,
      EntityType = h.EntityType,
      Action = h.Action,
      Snapshot = h.Snapshot,
      Diff = h.Diff,
      ChangedAt = h.ChangedAt,
      ChangedBy = new AssetHistoryChangedByDto {
        Id = h.ChangedBy!.Id,
        Name = h.ChangedBy.Name,
        Email = h.ChangedBy.Email,
        Role = h.ChangedBy.Role,
      },
    };
  }

  private static bool HistoryBelongsToComputer(
    AssetHistory history,
    string computerId,
    IReadOnlyCollection<string> peripheralIds) {
    if (history.EntityType == EntityType.COMPUTER)
      return history.EntityId == computerId;

    if (history.EntityType != EntityType.PERIPHERAL)
      return false;

    if (peripheralIds.Contains(history.EntityId))
      return true;

    if (history.Snapshot.RootElement.ValueKind != JsonValueKind.Object)
      return false;

    foreach (var property in history.Snapshot.RootElement.EnumerateObject()) {
      if (string.Equals(property.Name, "computerId", StringComparison.OrdinalIgnoreCase) &&
          property.Value.ValueKind == JsonValueKind.String) {
        return property.Value.GetString() == computerId;
      }
    }

    return false;
  }
}
