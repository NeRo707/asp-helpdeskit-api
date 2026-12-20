using System.Text.Json.Serialization;

namespace HelpdeskIT.Api.DTOs.Tickets;

public class AssignTicketDTO {
  [JsonPropertyName("id")]
  public string TicketId { get; set; } = string.Empty;

  [JsonPropertyName("assignedToId")]
  public string AssignedToId { get; set; } = string.Empty;
}
