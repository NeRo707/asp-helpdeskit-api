using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("ticket_comments")]
public class TicketComment {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("ticketId")]
  public string TicketId { get; set; } = string.Empty;

  [Required]
  [Column("authorId")]
  public string AuthorId { get; set; } = string.Empty;

  [Required]
  [Column("body")]
  public string Body { get; set; } = string.Empty;

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(TicketId))]
  public Ticket? Ticket { get; set; }

  [ForeignKey(nameof(AuthorId))]
  public User? Author { get; set; }
}
