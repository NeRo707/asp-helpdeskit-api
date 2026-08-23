using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Tickets;

public class CreateTicketDto {
  public string Title { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public TicketPriority Priority { get; set; } = TicketPriority.LOW;
  public string? ComputerId { get; set; }
}
