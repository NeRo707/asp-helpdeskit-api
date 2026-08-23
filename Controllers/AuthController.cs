using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HelpdeskIT.Api.DTOs.Users;
using HelpdeskIT.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
  private readonly IAuthService _authService;

  public AuthController(IAuthService authService) {
    _authService = authService;
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest request) {
    try {
      var result = await _authService.LoginAsync(request);
      return Ok(new {
        accessToken = result.Token,
        user = result.User
      });
    } catch (UnauthorizedAccessException ex) {
      return Unauthorized(new { message = ex.Message });
    }
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterRequest request) {
    try {
      var result = await _authService.RegisterAsync(request);
      return Ok(new {
        accessToken = result.Token,
        user = result.User
      });
    } catch (InvalidOperationException ex) {
      return Conflict(new { message = ex.Message });
    }
  }

  [HttpPost("logout")]
  [Authorize]
  public IActionResult Logout() {
    return Ok();
  }

  [HttpGet("me")]
  [Authorize]
  public async Task<IActionResult> Me() {
    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    if (string.IsNullOrEmpty(currentUserId))
      return Unauthorized();

    var user = await _authService.GetUserByIdAsync(currentUserId);
    if (user == null)
      return NotFound();

    return Ok(new { user.Id, user.Name, user.Email, user.Role, user.IsActive });
  }

}
