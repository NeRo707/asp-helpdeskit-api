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


  private Task<NetworkDevice?> FindRoomNetworkDeviceAsync(string roomId, string id) {
    return _context.NetworkDevices.FirstOrDefaultAsync(device => device.Id == id && device.RoomId == roomId);
  }
}
