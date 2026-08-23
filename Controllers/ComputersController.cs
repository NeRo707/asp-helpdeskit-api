using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComputersController : ControllerBase {
  private readonly IAssetService _assetService;

  public ComputersController(IAssetService assetService) {
    _assetService = assetService;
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
}
