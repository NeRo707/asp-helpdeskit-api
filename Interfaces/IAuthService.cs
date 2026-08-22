using HelpdeskIT.Api.DTOs.Users;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface IAuthService {
  Task<(string Token, object User)> LoginAsync(LoginRequest request);
  Task<(string Token, object User)> RegisterAsync(RegisterRequest request);
  Task<User?> GetUserByIdAsync(string userId);
}
