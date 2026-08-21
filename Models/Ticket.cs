using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("tickets")]
public class Ticket {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("title")]
  public string Title { get; set; } = string.Empty;

  [Required]
  [Column("description")]
  public string Description { get; set; } = string.Empty;

  [Column("status")]
  public TicketStatus Status { get; set; } = TicketStatus.OPEN;

  [Column("priority")]
  public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;

  [Required]
  [Column("reportedById")]
  public string ReportedById { get; set; } = string.Empty;

  [Column("assignedToId")]
  public string? AssignedToId { get; set; }

  [Column("computerId")]
  public string? ComputerId { get; set; }

  [Column("resolvedAt")]
  public DateTime? ResolvedAt { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(ReportedById))]
  public User? ReportedBy { get; set; }

  [ForeignKey(nameof(AssignedToId))]
  public User? AssignedTo { get; set; }

  [ForeignKey(nameof(ComputerId))]
  public Computer? Computer { get; set; }

  public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}
