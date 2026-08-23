using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase {
  private readonly IUserService _userService;

  public UsersController(IUserService userService) {
    _userService = userService;
  }

  [HttpGet]
  public async Task<IActionResult> GetUsers() {
    var users = await _userService.GetUsersAsync();
    return Ok(users);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetUser(string id) {
    var user = await _userService.GetUserByIdAsync(id);
    if (user == null)
      return NotFound();
    return Ok(user);
  }

  [HttpPost]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto) {
    try {
      var user = await _userService.CreateUserAsync(dto);
      return CreatedAtRoute(nameof(GetUser), new { id = user.Id }, user);
    } catch (ArgumentException ex) {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto dto) {
    try {
      var user = await _userService.UpdateUserAsync(id, dto);
      if (user == null)
        return NotFound();
      return Ok(user);
    } catch (ArgumentException ex) {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "ADMIN")]
  public async Task<IActionResult> DeleteUser(string id) {
    var success = await _userService.DeleteUserAsync(id);
    if (!success)
      return NotFound();
    return NoContent();
  }
}
