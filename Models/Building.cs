using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("buildings")]
public class Building {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("name")]
  public string Name { get; set; } = string.Empty;

  [Column("address")]
  public string? Address { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
