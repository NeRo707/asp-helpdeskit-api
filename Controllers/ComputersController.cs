using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Models;
using HelpdeskIT.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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
    var history = await _assetHistoryService.GetComputerHistoryAsync(id);
    if (history == null)
      return NotFound();
    return Ok(history);
  }

  [HttpPost("{id}/history")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> AddComputerHistory(string id, [FromBody] CreateManualHistoryDto dto) {
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return Unauthorized();

    var history = await _assetHistoryService.AddManualHistoryAsync(id, dto, currentUserId);
    if (history == null)
      return NotFound();

    return Ok(history);
  }

  [HttpDelete("{id}/history")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> DeleteComputerHistory(string id, [FromBody] DeleteHistoryEntriesDto dto) {
    var count = await _assetHistoryService.DeleteHistoryEntriesAsync(id, dto.Ids);
    if (count == null)
      return NotFound();

    return Ok(new { count });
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
    var existingPeripheral = await FindComputerPeripheralAsync(computerId, peripheralId);
    if (existingPeripheral == null)
      return NotFound();

    // 1. Snapshot the exact state before we apply the update
    var oldSnapshot = _assetHistoryService.CreateSnapshot(existingPeripheral);

    var peripheral = await _assetService.UpdatePeripheralAsync(peripheralId, dto);
    if (peripheral == null)
      return NotFound();

    // 2. Pass both the updated entity and its old snapshot for flawless diffing
    await LogAssetHistoryAsync(peripheral, EntityType.PERIPHERAL, "UPDATED", oldSnapshot);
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
      var existingComputer = await _assetService.GetComputerByIdAsync(id);
      if (existingComputer == null)
        return NotFound();

      // 1. Snapshot the exact state before we apply the update
      var oldSnapshot = _assetHistoryService.CreateSnapshot(existingComputer);

      var computer = await _assetService.UpdateComputerAsync(id, dto);
      if (computer == null)
        return NotFound();
      
      // 2. Pass both the updated entity and its old snapshot for flawless diffing
      await LogAssetHistoryAsync(computer, EntityType.COMPUTER, "UPDATED", oldSnapshot);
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

  private async Task LogAssetHistoryAsync<TEntity>(TEntity entity, EntityType entityType, string action, System.Text.Json.JsonDocument? oldSnapshot = null)
    where TEntity : class {
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return;

    await _assetHistoryService.LogActionAsync(entity, entityType, action, currentUserId, oldSnapshot);
  }
}
