using System.ComponentModel.DataAnnotations;

namespace HelpdeskIT.Api.DTOs.Tickets;

public class CreateTicketCommentDto {
  [Required, StringLength(5000, MinimumLength = 1)]
  public string Body { get; set; } = string.Empty;
}
