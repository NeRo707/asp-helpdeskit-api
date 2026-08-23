using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class CreatePeripheralDto {
  public string? ComputerId { get; set; }
  public string RoomId { get; set; } = string.Empty;
  public PeripheralType Type { get; set; }
  public string? Brand { get; set; }
  public string? Model { get; set; }
  public string? SerialNumber { get; set; }
  public DateTime? PurchaseDate { get; set; }
  public DateTime? WarrantyEnd { get; set; }
  public AssetStatus Status { get; set; } = AssetStatus.ACTIVE;
  public string? Notes { get; set; }
}
