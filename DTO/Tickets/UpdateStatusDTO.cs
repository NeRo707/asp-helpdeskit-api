using System.Text.Json.Serialization;
using HelpdeskIT.Api.Models;

public class UpdateStatusDTO {
  [JsonPropertyName("id")]
  public string TicketId { get; set; }

  [JsonPropertyName("status")]
  public TicketStatus Status { get; set; }
}
