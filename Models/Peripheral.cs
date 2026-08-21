using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("peripherals")]
public class Peripheral {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Column("computerId")]
  public string? ComputerId { get; set; }

  [Column("roomId")]
  public string? RoomId { get; set; }

  [Column("type")]
  public PeripheralType Type { get; set; }

  [Column("brand")]
  public string? Brand { get; set; }

  [Column("model")]
  public string? Model { get; set; }

  [Column("serialNumber")]
  public string? SerialNumber { get; set; }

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

  [ForeignKey(nameof(ComputerId))]
  public Computer? Computer { get; set; }

  [ForeignKey(nameof(RoomId))]
  public Room? Room { get; set; }
}
