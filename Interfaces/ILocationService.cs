using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface ILocationService {
  Task<IEnumerable<Building>> GetBuildingsAsync();
  Task<Building?> GetBuildingByIdAsync(string id);
  Task<Building> CreateBuildingAsync(CreateBuildingDto dto);
  Task<Building?> UpdateBuildingAsync(string id, UpdateBuildingDto dto);
  Task<bool> DeleteBuildingAsync(string id);

  Task<IEnumerable<Room>> GetRoomsAsync();
  Task<Room?> GetRoomByIdAsync(string id);
  Task<Room> CreateRoomAsync(CreateRoomDto dto);
  Task<Room?> UpdateRoomAsync(string id, UpdateRoomDto dto);
  Task<bool> DeleteRoomAsync(string id);
}
