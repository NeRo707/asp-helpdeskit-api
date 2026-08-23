using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PeripheralsController : ControllerBase {
  private readonly IAssetService _assetService;

  public PeripheralsController(IAssetService assetService) {
    _assetService = assetService;
  }

  [HttpGet]
  public async Task<IActionResult> GetPeripherals() {
    var peripherals = await _assetService.GetPeripheralsAsync();
    return Ok(peripherals);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetPeripheral(string id) {
    var peripheral = await _assetService.GetPeripheralByIdAsync(id);
    if (peripheral == null)
      return NotFound();
    return Ok(peripheral);
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> CreatePeripheral([FromBody] CreatePeripheralDto dto) {
    var peripheral = await _assetService.CreatePeripheralAsync(dto);
    return CreatedAtAction(nameof(GetPeripheral), new { id = peripheral.Id }, peripheral);
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdatePeripheral(string id, [FromBody] UpdatePeripheralDto dto) {
    var peripheral = await _assetService.UpdatePeripheralAsync(id, dto);
    if (peripheral == null)
      return NotFound();
    return Ok(peripheral);
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeletePeripheral(string id) {
    var success = await _assetService.DeletePeripheralAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }
}
