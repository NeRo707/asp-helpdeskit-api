using System.Text.Json.Serialization;
using HelpdeskIT.Api.Models;

public class UpdateStatusDTO {
  [JsonPropertyName("id")]
  public string TicketId { get; set; } = string.Empty;

  [JsonPropertyName("status")]
  public TicketStatus Status { get; set; }
}
