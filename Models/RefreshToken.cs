using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskIT.Api.Models;

[Table("refresh_tokens")]
public class RefreshToken {
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  [Column("id")]
  public string Id { get; set; } = Guid.NewGuid().ToString("D");

  [Required]
  [Column("token")]
  public string Token { get; set; } = string.Empty;

  [Required]
  [Column("userId")]
  public string UserId { get; set; } = string.Empty;

  [Column("expiresAt")]
  public DateTime ExpiresAt { get; set; }

  [Column("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [ForeignKey(nameof(UserId))]
  public User? User { get; set; }
}
