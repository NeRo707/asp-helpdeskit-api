using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskIT.Api.Services;

public class UserService : IUserService {
  private readonly AppDbContext _context;

  public UserService(AppDbContext context) {
    _context = context;
  }

  public async Task<IEnumerable<object>> GetUsersAsync() {
    return await _context.Users
        .Select(u => new { u.Id, u.Name, u.Email, u.Role, u.IsActive, u.CreatedAt })
        .ToListAsync();
  }

  public async Task<object?> GetUserByIdAsync(string id) {
    return await _context.Users
        .Where(u => u.Id == id)
        .Select(u => new { u.Id, u.Name, u.Email, u.Role, u.IsActive, u.CreatedAt })
        .FirstOrDefaultAsync();
  }

  public async Task<User> CreateUserAsync(CreateUserDto dto) {
    if (await _context.Users.AnyAsync(u => u.Email == dto.Email)) {
      throw new ArgumentException("Email already in use");
    }

    var user = new User {
      Name = dto.Name,
      Email = dto.Email,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
      Role = dto.Role
    };

    _context.Users.Add(user);
    await _context.SaveChangesAsync();
    return user;
  }

  public async Task<User?> UpdateUserAsync(string id, UpdateUserDto dto) {
    var user = await _context.Users.FindAsync(id);
    if (user == null)
      return null;

    if (dto.Email != null && dto.Email != user.Email) {
      if (await _context.Users.AnyAsync(u => u.Email == dto.Email)) {
        throw new ArgumentException("Email already in use");
      }
      user.Email = dto.Email;
    }

    if (dto.Name != null)
      user.Name = dto.Name;
    if (dto.Role.HasValue)
      user.Role = dto.Role.Value;
    if (dto.IsActive.HasValue)
      user.IsActive = dto.IsActive.Value;

    user.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return user;
  }

  public async Task<bool> DeleteUserAsync(string id) {
    var user = await _context.Users.FindAsync(id);
    if (user == null)
      return false;

    _context.Users.Remove(user);
    await _context.SaveChangesAsync();
    return true;
  }
}
