using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class CreateNetworkDeviceDto {
  public string RoomId { get; set; } = string.Empty;
  public NetworkDeviceType Type { get; set; }
  public string? Hostname { get; set; }
  public string? IpAddress { get; set; }
  public string? MacAddress { get; set; }
  public string? Brand { get; set; }
  public string? Model { get; set; }
  public string? SerialNumber { get; set; }
  public int? Ports { get; set; }
  public AssetStatus Status { get; set; } = AssetStatus.ACTIVE;
  public DateTime? PurchaseDate { get; set; }
  public DateTime? WarrantyEnd { get; set; }
  public string? Notes { get; set; }
}
