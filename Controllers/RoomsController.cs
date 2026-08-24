using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/buildings/{buildingId}/[controller]")]
[Authorize]
public class RoomsController : ControllerBase {
  private readonly ILocationService _locationService;

  public RoomsController(ILocationService locationService) {
    _locationService = locationService;
  }

  [HttpGet]
  public async Task<IActionResult> GetRooms() {
    var rooms = await _locationService.GetRoomsAsync();
    return Ok(rooms);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetRoom(string id) {
    var room = await _locationService.GetRoomByIdAsync(id);
    if (room == null)
      return NotFound();
    return Ok(room);
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto dto) {
    try {
      var room = await _locationService.CreateRoomAsync(dto);
      return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    } catch (ArgumentException ex) {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> UpdateRoom(string id, [FromBody] UpdateRoomDto dto) {
    var room = await _locationService.UpdateRoomAsync(id, dto);
    if (room == null)
      return NotFound();
    return Ok(room);
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteRoom(string id) {
    var success = await _locationService.DeleteRoomAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }
}
