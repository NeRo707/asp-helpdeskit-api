using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BuildingsController : ControllerBase {
  private readonly ILocationService _locationService;

  public BuildingsController(ILocationService locationService) {
    _locationService = locationService;
  }

  [HttpGet]
  public async Task<IActionResult> GetBuildings() {
    var buildings = await _locationService.GetBuildingsAsync();
    return Ok(buildings);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetBuilding(string id) {
    var building = await _locationService.GetBuildingByIdAsync(id);
    if (building == null)
      return NotFound();
    return Ok(building);
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> CreateBuilding([FromBody] CreateBuildingDto dto) {
    var building = await _locationService.CreateBuildingAsync(dto);
    return CreatedAtAction(nameof(GetBuilding), new { id = building.Id }, building);
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> UpdateBuilding(string id, [FromBody] UpdateBuildingDto dto) {
    var building = await _locationService.UpdateBuildingAsync(id, dto);
    if (building == null)
      return NotFound();
    return Ok(building);
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteBuilding(string id) {
    var success = await _locationService.DeleteBuildingAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }
}
