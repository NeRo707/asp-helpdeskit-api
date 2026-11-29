using System.ComponentModel.DataAnnotations;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Users;

public class CreateUserDto {
  [Required, StringLength(100, MinimumLength = 2)]
  public string Name { get; set; } = string.Empty;
  [Required, EmailAddress, StringLength(256)]
  public string Email { get; set; } = string.Empty;
  [Required, StringLength(128, MinimumLength = 8)]
  public string Password { get; set; } = string.Empty;
  public Role Role { get; set; } = Role.USER;
}
