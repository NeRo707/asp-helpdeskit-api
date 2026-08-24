using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.DTOs.Assets;
using HelpdeskIT.Api.Models;
using HelpdeskIT.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComputersController : ControllerBase {
  private readonly IAssetService _assetService;
  private readonly AppDbContext _context;
  private readonly AssetHistoryService _assetHistoryService;

  public ComputersController(
    IAssetService assetService,
    AppDbContext context,
    AssetHistoryService assetHistoryService) {
    _assetService = assetService;
    _context = context;
    _assetHistoryService = assetHistoryService;
  }

  [HttpGet]
  public async Task<IActionResult> GetComputers() {
    var computers = await _assetService.GetComputersAsync();
    return Ok(computers);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetComputer(string id) {
    var computer = await _assetService.GetComputerByIdAsync(id);
    if (computer == null)
      return NotFound();
    return Ok(computer);
  }

  [HttpGet("{id}/history")]
  public async Task<IActionResult> GetComputerHistory(string id) {
    var computerExists = await _context.Computers.AnyAsync(c => c.Id == id);
    if (!computerExists)
      return NotFound();

    var peripheralIds = await _context.Peripherals
      .Where(p => p.ComputerId == id)
      .Select(p => p.Id)
      .ToListAsync();

    var history = (await _context.AssetHistories
      .Where(h =>
        (h.EntityType == EntityType.COMPUTER && h.EntityId == id) ||
        h.EntityType == EntityType.PERIPHERAL)
      .Include(h => h.ChangedBy)
      .OrderByDescending(h => h.ChangedAt)
      .ToListAsync())
      .Where(h => HistoryBelongsToComputer(h, id, peripheralIds))
      .Select(h => new {
        h.Id,
        h.EntityId,
        h.EntityType,
        h.Action,
        h.Snapshot,
        h.Diff,
        h.ChangedAt,
        ChangedBy = new {
          h.ChangedBy!.Id,
          h.ChangedBy.Name,
          h.ChangedBy.Email,
          h.ChangedBy.Role,
        },
      })
      .ToList();

    return Ok(history);
  }

  [HttpPost("{id}/history")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> AddComputerHistory(string id, [FromBody] CreateManualHistoryDto dto) {
    if (!await _context.Computers.AnyAsync(c => c.Id == id))
      return NotFound();

    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return Unauthorized();

    var history = new AssetHistory {
      EntityId = id,
      EntityType = EntityType.COMPUTER,
      Action = dto.Action,
      Snapshot = JsonSerializer.SerializeToDocument(new { note = dto.Note }),
      ChangedById = currentUserId,
    };

    _context.AssetHistories.Add(history);
    await _context.SaveChangesAsync();

    return Ok(await GetHistoryEntryAsync(history.Id));
  }

  [HttpDelete("{id}/history")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> DeleteComputerHistory(string id, [FromBody] DeleteHistoryEntriesDto dto) {
    if (!await _context.Computers.AnyAsync(c => c.Id == id))
      return NotFound();

    var peripheralIds = await _context.Peripherals
      .Where(p => p.ComputerId == id)
      .Select(p => p.Id)
      .ToListAsync();

    var entries = (await _context.AssetHistories
      .Where(h => dto.Ids.Contains(h.Id))
      .ToListAsync())
      .Where(h => HistoryBelongsToComputer(h, id, peripheralIds))
      .ToList();

    _context.AssetHistories.RemoveRange(entries);
    await _context.SaveChangesAsync();
    return Ok(new { count = entries.Count });
  }

  [HttpGet("{computerId}/peripherals")]
  public async Task<IActionResult> GetComputerPeripherals(string computerId) {
    if (!await _context.Computers.AnyAsync(c => c.Id == computerId))
      return NotFound();

    return Ok(await _context.Peripherals
      .Where(p => p.ComputerId == computerId)
      .OrderByDescending(p => p.CreatedAt)
      .ToListAsync());
  }

  [HttpPost("{computerId}/peripherals")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> CreateComputerPeripheral(string computerId, [FromBody] CreatePeripheralDto dto) {
    var computer = await _context.Computers.FindAsync(computerId);
    if (computer == null)
      return NotFound();

    dto.ComputerId = computerId;
    dto.RoomId = computer.RoomId;
    var peripheral = await _assetService.CreatePeripheralAsync(dto);
    await LogAssetHistoryAsync(peripheral, EntityType.PERIPHERAL, "CREATED");
    return CreatedAtAction(nameof(GetComputerPeripheral), new { computerId, peripheralId = peripheral.Id }, peripheral);
  }

  [HttpGet("{computerId}/peripherals/{peripheralId}")]
  public async Task<IActionResult> GetComputerPeripheral(string computerId, string peripheralId) {
    var peripheral = await FindComputerPeripheralAsync(computerId, peripheralId);
    return peripheral == null ? NotFound() : Ok(peripheral);
  }

  [HttpPatch("{computerId}/peripherals/{peripheralId}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateComputerPeripheral(
    string computerId,
    string peripheralId,
    [FromBody] UpdatePeripheralDto dto) {
    if (await FindComputerPeripheralAsync(computerId, peripheralId) == null)
      return NotFound();

    var peripheral = await _assetService.UpdatePeripheralAsync(peripheralId, dto);
    if (peripheral == null)
      return NotFound();

    await LogAssetHistoryAsync(peripheral, EntityType.PERIPHERAL, "UPDATED");
    return Ok(peripheral);
  }

  [HttpDelete("{computerId}/peripherals/{peripheralId}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteComputerPeripheral(string computerId, string peripheralId) {
    var peripheral = await FindComputerPeripheralAsync(computerId, peripheralId);
    if (peripheral == null)
      return NotFound();

    await _assetService.DeletePeripheralAsync(peripheralId);
    await LogAssetHistoryAsync(peripheral, EntityType.PERIPHERAL, "DELETED");
    return NoContent();
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> CreateComputer([FromBody] CreateComputerDto dto) {
    try {
      var computer = await _assetService.CreateComputerAsync(dto);
      return CreatedAtAction(nameof(GetComputer), new { id = computer.Id }, computer);
    } catch (ArgumentException ex) {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateComputer(string id, [FromBody] UpdateComputerDto dto) {
    try {
      var computer = await _assetService.UpdateComputerAsync(id, dto);
      if (computer == null)
        return NotFound();
      return Ok(computer);
    } catch (ArgumentException ex) {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteComputer(string id) {
    var success = await _assetService.DeleteComputerAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }

  private string? GetCurrentUserId() =>
    User.FindFirstValue(ClaimTypes.NameIdentifier) ??
    User.FindFirstValue(JwtRegisteredClaimNames.Sub);

  private async Task<Peripheral?> FindComputerPeripheralAsync(string computerId, string peripheralId) {
    return await _context.Peripherals
      .FirstOrDefaultAsync(p => p.Id == peripheralId && p.ComputerId == computerId);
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

  private async Task LogAssetHistoryAsync<TEntity>(TEntity entity, EntityType entityType, string action)
    where TEntity : class {
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return;

    await _assetHistoryService.LogActionAsync(entity, entityType, action, currentUserId);
    await _context.SaveChangesAsync();
  }

  private async Task<object> GetHistoryEntryAsync(string id) {
    return await _context.AssetHistories
      .Where(h => h.Id == id)
      .Include(h => h.ChangedBy)
      .Select(h => new {
        h.Id,
        h.EntityId,
        h.EntityType,
        h.Action,
        h.Snapshot,
        h.Diff,
        h.ChangedAt,
        ChangedBy = new {
          h.ChangedBy!.Id,
          h.ChangedBy.Name,
          h.ChangedBy.Email,
          h.ChangedBy.Role,
        },
      })
      .SingleAsync();
  }
}
