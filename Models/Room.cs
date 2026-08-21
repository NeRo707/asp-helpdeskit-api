using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("rooms")]
public class Room {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("buildingId")]
  public string BuildingId { get; set; } = string.Empty;

  [Required]
  [Column("name")]
  public string Name { get; set; } = string.Empty;

  [Column("floor")]
  public string? Floor { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(BuildingId))]
  public Building? Building { get; set; }

  public ICollection<Computer> Computers { get; set; } = new List<Computer>();
  public ICollection<Peripheral> Peripherals { get; set; } = new List<Peripheral>();
  public ICollection<NetworkDevice> NetworkDevices { get; set; } = new List<NetworkDevice>();
}
