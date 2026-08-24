using System.ComponentModel.DataAnnotations;

namespace HelpdeskIT.Api.DTOs.Assets;

public class CreateManualHistoryDto {
  [Required]
  public string Action { get; set; } = string.Empty;

  public string? Note { get; set; }
}
