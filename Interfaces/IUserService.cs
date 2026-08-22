using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface IUserService {
  Task<IEnumerable<object>> GetUsersAsync();
  Task<object?> GetUserByIdAsync(string id);
  Task<User> CreateUserAsync(CreateUserDto dto);
  Task<User?> UpdateUserAsync(string id, UpdateUserDto dto);
  Task<bool> DeleteUserAsync(string id);
}
