using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Tickets;

public class UpdateTicketDto {
  public string? Title { get; set; }
  public string? Description { get; set; }
  public TicketStatus? Status { get; set; }
  public TicketPriority? Priority { get; set; }
  public string? AssignedToId { get; set; }
  public string? ComputerId { get; set; }
}
