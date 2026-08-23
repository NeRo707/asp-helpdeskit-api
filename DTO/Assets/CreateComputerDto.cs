using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class CreateComputerDto {
  public string RoomId { get; set; } = string.Empty;
  public string? OwnerId { get; set; }
  public string Hostname { get; set; } = string.Empty;
  public string? IpAddress { get; set; }
  public string? MacAddress { get; set; }
  public string? Os { get; set; }
  public string? OsVersion { get; set; }
  public string? Cpu { get; set; }
  public int? RamGb { get; set; }
  public int? StorageGb { get; set; }
  public DateTime? PurchaseDate { get; set; }
  public DateTime? WarrantyEnd { get; set; }
  public AssetStatus Status { get; set; } = AssetStatus.ACTIVE;
  public string? Notes { get; set; }
}
