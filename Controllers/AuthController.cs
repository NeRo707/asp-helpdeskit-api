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
  private readonly IWebHostEnvironment _environment;

  public AuthController(IAuthService authService, IWebHostEnvironment environment) {
    _authService = authService;
    _environment = environment;
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest request) {
    try {
      var result = await _authService.LoginAsync(request);
      SetAccessTokenCookie(result.Token);
      return Ok(new { user = result.User });
    } catch (UnauthorizedAccessException ex) {
      return Unauthorized(new { message = ex.Message });
    }
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterRequest request) {
    try {
      var result = await _authService.RegisterAsync(request);
      SetAccessTokenCookie(result.Token);
      return Ok(new { user = result.User });
    } catch (InvalidOperationException ex) {
      return Conflict(new { message = ex.Message });
    }
  }

  [HttpPost("logout")]
  [Authorize]
  public IActionResult Logout() {
    Response.Cookies.Delete("accessToken", CookieOptions());
    return Ok();
  }

  [HttpGet("current-user")]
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

  private void SetAccessTokenCookie(string token) {
    Response.Cookies.Append("accessToken", token, new CookieOptions {
      HttpOnly = true,
      Secure = !_environment.IsDevelopment(),
      SameSite = SameSiteMode.Lax,
      Path = "/",
      Expires = DateTimeOffset.UtcNow.AddHours(2)
    });
  }

  private CookieOptions CookieOptions() => new() {
    HttpOnly = true,
    Secure = !_environment.IsDevelopment(),
    SameSite = SameSiteMode.Lax,
    Path = "/"
  };

}
