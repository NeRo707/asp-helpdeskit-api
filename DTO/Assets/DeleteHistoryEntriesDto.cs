using System.ComponentModel.DataAnnotations;

namespace HelpdeskIT.Api.DTOs.Assets;

public class DeleteHistoryEntriesDto {
  [Required]
  [MinLength(1)]
  public List<string> Ids { get; set; } = [];
}
