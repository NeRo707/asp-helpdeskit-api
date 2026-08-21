using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("network_devices")]
public class NetworkDevice {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Column("roomId")]
  public string? RoomId { get; set; }

  [Column("type")]
  public NetworkDeviceType Type { get; set; }

  [Column("hostname")]
  public string? Hostname { get; set; }

  [Column("ipAddress")]
  public string? IpAddress { get; set; }

  [Column("macAddress")]
  public string? MacAddress { get; set; }

  [Column("brand")]
  public string? Brand { get; set; }

  [Column("model")]
  public string? Model { get; set; }

  [Column("serialNumber")]
  public string? SerialNumber { get; set; }

  [Column("ports")]
  public int? Ports { get; set; }

  [Column("status")]
  public AssetStatus Status { get; set; } = AssetStatus.ACTIVE;

  [Column("purchaseDate")]
  public DateTime? PurchaseDate { get; set; }

  [Column("warrantyEnd")]
  public DateTime? WarrantyEnd { get; set; }

  [Column("notes")]
  public string? Notes { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(RoomId))]
  public Room? Room { get; set; }
}
