using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("computers")]
public class Computer {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("roomId")]
  public string RoomId { get; set; } = string.Empty;

  [Column("ownerId")]
  public string? OwnerId { get; set; }

  [Required]
  [Column("hostname")]
  public string Hostname { get; set; } = string.Empty;

  [Column("ipAddress")]
  public string? IpAddress { get; set; }

  [Column("macAddress")]
  public string? MacAddress { get; set; }

  [Column("os")]
  public string? Os { get; set; }

  [Column("osVersion")]
  public string? OsVersion { get; set; }

  [Column("cpu")]
  public string? Cpu { get; set; }

  [Column("ramGb")]
  public int? RamGb { get; set; }

  [Column("storageGb")]
  public int? StorageGb { get; set; }

  [Column("purchaseDate")]
  public DateTime? PurchaseDate { get; set; }

  [Column("warrantyEnd")]
  public DateTime? WarrantyEnd { get; set; }

  [Column("status")]
  public AssetStatus Status { get; set; } = AssetStatus.ACTIVE;

  [Column("notes")]
  public string? Notes { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(RoomId))]
  public Room? Room { get; set; }

  [ForeignKey(nameof(OwnerId))]
  public User? Owner { get; set; }

  public ICollection<Peripheral> Peripherals { get; set; } = new List<Peripheral>();
  public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
