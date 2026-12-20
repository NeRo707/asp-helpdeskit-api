using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HelpdeskIT.Api.Models;

[Table("users")]
public class User {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("name")]
  public string Name { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  [Column("email")]
  public string Email { get; set; } = string.Empty;

  [Required]
  [Column("passwordHash")]
  [JsonIgnore]
  public string PasswordHash { get; set; } = string.Empty;

  [Column("role")]
  public Role Role { get; set; } = Role.USER;

  [Column("isActive")]
  public bool IsActive { get; set; } = true;

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [Column("updatedAt")]
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  // Navigation properties
  [InverseProperty("ReportedBy")]
  public ICollection<Ticket> ReportedTickets { get; set; } = new List<Ticket>();

  [InverseProperty("AssignedTo")]
  public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();

  public ICollection<Computer> OwnedComputers { get; set; } = new List<Computer>();
  public ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();
  public ICollection<AssetHistory> AssetHistoryLogs { get; set; } = new List<AssetHistory>();
  public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
