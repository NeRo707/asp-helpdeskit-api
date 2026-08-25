using System.Text.Json;
using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.DTOs.Assets;

public class AssetHistoryDto {
  public string Id { get; set; }
  public string EntityId { get; set; }
  public EntityType EntityType { get; set; }
  public string Action { get; set; }
  public JsonDocument Snapshot { get; set; }
  public JsonDocument? Diff { get; set; }
  public DateTime ChangedAt { get; set; }
  public AssetHistoryChangedByDto ChangedBy { get; set; }
}

public class AssetHistoryChangedByDto {
  public string Id { get; set; }
  public string Name { get; set; }
  public string Email { get; set; }
  public Role Role { get; set; }
}
