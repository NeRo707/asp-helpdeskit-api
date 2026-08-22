using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.DTOs.Users;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HelpdeskIT.Api.Services;

public class AuthService : IAuthService {
  private readonly AppDbContext _context;
  private readonly IConfiguration _configuration;

  public AuthService(AppDbContext context, IConfiguration configuration) {
    _context = context;
    _configuration = configuration;
  }

  public async Task<(string Token, object User)> LoginAsync(LoginRequest request) {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
    if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) {
      throw new UnauthorizedAccessException("Invalid email or password");
    }

    if (!user.IsActive) {
      throw new UnauthorizedAccessException("User is inactive");
    }

    var token = GenerateJwtToken(user);
    return (token, new { user.Id, user.Name, user.Email, user.Role });
  }

  public async Task<(string Token, object User)> RegisterAsync(RegisterRequest request) {
    var exists = await _context.Users.AnyAsync(u => u.Email == request.Email);
    if (exists) {
      throw new InvalidOperationException("A user with this email already exists");
    }

    var user = new User {
      Name = request.Name,
      Email = request.Email,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
      Role = Role.USER,
      IsActive = true
    };

    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    var token = GenerateJwtToken(user);
    return (token, new { user.Id, user.Name, user.Email, user.Role });
  }

  public async Task<User?> GetUserByIdAsync(string userId) {
    return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
  }

  private string GenerateJwtToken(User user) {
    var jwtSecret = _configuration["JwtSettings:Secret"] ?? "super_secret_jwt_key_that_is_at_least_32_bytes_long";
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.UTF8.GetBytes(jwtSecret);

    var claims = new List<Claim> {
      new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
      new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
      new Claim(JwtRegisteredClaimNames.Email, user.Email),
      new Claim("name", user.Name),
      new Claim(ClaimTypes.Role, user.Role.ToString())
    };

    var tokenDescriptor = new SecurityTokenDescriptor {
      Subject = new ClaimsIdentity(claims),
      Expires = DateTime.UtcNow.AddHours(2),
      SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }
}
