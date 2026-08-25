using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NetworkDevicesController : ControllerBase {
  private readonly IAssetService _assetService;
  private readonly AppDbContext _context;

  public NetworkDevicesController(IAssetService assetService, AppDbContext context) {
    _assetService = assetService;
    _context = context;
  }

  [HttpGet]
  public async Task<IActionResult> GetNetworkDevices() {
    var devices = await _assetService.GetNetworkDevicesAsync();
    return Ok(devices);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetNetworkDevice(string id) {
    var device = await _assetService.GetNetworkDeviceByIdAsync(id);
    if (device == null)
      return NotFound();
    return Ok(device);
  }

  [HttpGet("/api/buildings/{buildingId}/rooms/{roomId}/netdevices")]
  public async Task<IActionResult> GetRoomNetworkDevices(string buildingId, string roomId) {
    if (!await RoomBelongsToBuildingAsync(buildingId, roomId))
      return NotFound();

    var devices = await _context.NetworkDevices
      .Where(device => device.RoomId == roomId)
      .OrderByDescending(device => device.CreatedAt)
      .ToListAsync();
    return Ok(devices);
  }

  [HttpGet("/api/buildings/{buildingId}/rooms/{roomId}/netdevices/{id}")]
  public async Task<IActionResult> GetRoomNetworkDevice(string buildingId, string roomId, string id) {
    if (!await RoomBelongsToBuildingAsync(buildingId, roomId))
      return NotFound();

    var device = await FindRoomNetworkDeviceAsync(roomId, id);
    return device == null ? NotFound() : Ok(device);
  }

  [HttpPost("/api/buildings/{buildingId}/rooms/{roomId}/netdevices")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> CreateRoomNetworkDevice(
    string buildingId,
    string roomId,
    [FromBody] CreateNetworkDeviceDto dto) {
    if (!await RoomBelongsToBuildingAsync(buildingId, roomId))
      return NotFound();

    dto.RoomId = roomId;
    var device = await _assetService.CreateNetworkDeviceAsync(dto);
    return CreatedAtAction(nameof(GetRoomNetworkDevice), new { buildingId, roomId, id = device.Id }, device);
  }

  [HttpPatch("/api/buildings/{buildingId}/rooms/{roomId}/netdevices/{id}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateRoomNetworkDevice(
    string buildingId,
    string roomId,
    string id,
    [FromBody] UpdateNetworkDeviceDto dto) {
    if (!await RoomBelongsToBuildingAsync(buildingId, roomId) ||
        await FindRoomNetworkDeviceAsync(roomId, id) == null)
      return NotFound();

    // This scoped endpoint must not allow moving a device to another room.
    dto.RoomId = null;
    var device = await _assetService.UpdateNetworkDeviceAsync(id, dto);
    return device == null ? NotFound() : Ok(device);
  }

  [HttpDelete("/api/buildings/{buildingId}/rooms/{roomId}/netdevices/{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteRoomNetworkDevice(string buildingId, string roomId, string id) {
    if (!await RoomBelongsToBuildingAsync(buildingId, roomId) ||
        await FindRoomNetworkDeviceAsync(roomId, id) == null)
      return NotFound();

    await _assetService.DeleteNetworkDeviceAsync(id);
    return NoContent();
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> CreateNetworkDevice([FromBody] CreateNetworkDeviceDto dto) {
    var device = await _assetService.CreateNetworkDeviceAsync(dto);
    return CreatedAtAction(nameof(GetNetworkDevice), new { id = device.Id }, device);
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateNetworkDevice(string id, [FromBody] UpdateNetworkDeviceDto dto) {
    var device = await _assetService.UpdateNetworkDeviceAsync(id, dto);
    if (device == null)
      return NotFound();
    return Ok(device);
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteNetworkDevice(string id) {
    var success = await _assetService.DeleteNetworkDeviceAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }

  private Task<bool> RoomBelongsToBuildingAsync(string buildingId, string roomId) {
    return _context.Rooms.AnyAsync(room => room.Id == roomId && room.BuildingId == buildingId);
  }

  private Task<NetworkDevice?> FindRoomNetworkDeviceAsync(string roomId, string id) {
    return _context.NetworkDevices.FirstOrDefaultAsync(device => device.Id == id && device.RoomId == roomId);
  }
}
