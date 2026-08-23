using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class UpdateComputerDto {
  public string? RoomId { get; set; }
  public string? OwnerId { get; set; }
  public string? Hostname { get; set; }
  public string? IpAddress { get; set; }
  public string? MacAddress { get; set; }
  public string? Os { get; set; }
  public string? OsVersion { get; set; }
  public string? Cpu { get; set; }
  public int? RamGb { get; set; }
  public int? StorageGb { get; set; }
  public DateTime? PurchaseDate { get; set; }
  public DateTime? WarrantyEnd { get; set; }
  public AssetStatus? Status { get; set; }
  public string? Notes { get; set; }
}
