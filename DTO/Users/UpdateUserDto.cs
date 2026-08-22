using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Users;

public class UpdateUserDto {
  public string? Name { get; set; }
  public string? Email { get; set; }
  public Role? Role { get; set; }
  public bool? IsActive { get; set; }
}
