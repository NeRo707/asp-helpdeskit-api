namespace HelpdeskIT.Api.DTOs.Locations;

public class CreateRoomDto {
  public string BuildingId { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;
  public string? Floor { get; set; }
}
