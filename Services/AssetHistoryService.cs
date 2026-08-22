using System.Text.Json;
using System.Text.Json.Serialization;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Services;

public class AssetHistoryService {
  private readonly AppDbContext _context;

  public AssetHistoryService(AppDbContext context) {
    _context = context;
  }

  public async Task LogActionAsync<TEntity>(TEntity entity, EntityType type, string action, string changedById) where TEntity : class {
    var options = new JsonSerializerOptions {
      ReferenceHandler = ReferenceHandler.IgnoreCycles,
      WriteIndented = false
    };

    var snapshotJson = JsonSerializer.Serialize(entity, options);
    var snapshotDoc = JsonDocument.Parse(snapshotJson);

    // Get the Id property value via reflection for simplicity
    var idProperty = entity.GetType().GetProperty("Id");
    var entityId = idProperty?.GetValue(entity)?.ToString() ?? string.Empty;

    var history = new AssetHistory {
      EntityId = entityId,
      EntityType = type,
      Action = action,
      Snapshot = snapshotDoc,
      Diff = null, // Calculating precise diffs requires more logic, omitted for brevity
      ChangedById = changedById,
      ChangedAt = DateTime.UtcNow
    };

    _context.AssetHistories.Add(history);
    // Note: We don't call SaveChangesAsync here, assuming the caller will call it
    // as part of the same transaction.
  }
}
