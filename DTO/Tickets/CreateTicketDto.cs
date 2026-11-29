using System.ComponentModel.DataAnnotations;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Tickets;

public class CreateTicketDto {
  [Required, StringLength(200, MinimumLength = 1)]
  public string Title { get; set; } = string.Empty;
  [Required, StringLength(5000, MinimumLength = 1)]
  public string Description { get; set; } = string.Empty;
  public TicketPriority Priority { get; set; } = TicketPriority.LOW;
  public string? ComputerId { get; set; }
}
