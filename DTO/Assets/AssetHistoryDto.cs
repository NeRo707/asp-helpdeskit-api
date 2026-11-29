using System.Text.Json;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class AssetHistoryDto {
  public required string Id { get; set; }
  public required string EntityId { get; set; }
  public EntityType EntityType { get; set; }
  public required string Action { get; set; }
  public required JsonDocument Snapshot { get; set; }
  public JsonDocument? Diff { get; set; }
  public DateTime ChangedAt { get; set; }
  public required AssetHistoryChangedByDto ChangedBy { get; set; }
}

public class AssetHistoryChangedByDto {
  public required string Id { get; set; }
  public required string Name { get; set; }
  public required string Email { get; set; }
  public Role Role { get; set; }
}
