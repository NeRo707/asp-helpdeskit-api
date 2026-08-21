using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace HelpdeskIT.Api.Models;

[Table("asset_history")]
public class AssetHistory {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("entityId")]
  public string EntityId { get; set; } = string.Empty;

  [Column("entityType")]
  public EntityType EntityType { get; set; }

  [Required]
  [Column("action")]
  public string Action { get; set; } = string.Empty;

  [Required]
  [Column("snapshot", TypeName = "jsonb")]
  public JsonDocument Snapshot { get; set; } = null!;

  [Column("diff", TypeName = "jsonb")]
  public JsonDocument? Diff { get; set; }

  [Required]
  [Column("changedById")]
  public string ChangedById { get; set; } = string.Empty;

  [Column("changedAt")]
  public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(ChangedById))]
  public User? ChangedBy { get; set; }
}
