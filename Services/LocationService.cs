using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskIT.Api.Services;

public class LocationService : ILocationService {
  private readonly AppDbContext _context;

  public LocationService(AppDbContext context) {
    _context = context;
  }

  public async Task<IEnumerable<Building>> GetBuildingsAsync() {
    return await _context.Buildings.Include(b => b.Rooms).ToListAsync();
  }

  public async Task<Building?> GetBuildingByIdAsync(string id) {
    return await _context.Buildings
      .Include(b => b.Rooms)
      .ThenInclude(r => r.Computers)
      .FirstOrDefaultAsync(b => b.Id == id);
  }

  public async Task<Building> CreateBuildingAsync(CreateBuildingDto dto) {
    var building = new Building {
      Name = dto.Name,
      Address = dto.Address
    };
    _context.Buildings.Add(building);
    await _context.SaveChangesAsync();
    return building;
  }

  public async Task<Building?> UpdateBuildingAsync(string id, UpdateBuildingDto dto) {
    var building = await _context.Buildings.FindAsync(id);
    if (building == null)
      return null;

    if (dto.Name != null)
      building.Name = dto.Name;
    if (dto.Address != null)
      building.Address = dto.Address;

    building.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return building;
  }

  public async Task<bool> DeleteBuildingAsync(string id) {
    var building = await _context.Buildings.FindAsync(id);
    if (building == null)
      return false;

    _context.Buildings.Remove(building);
    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<IEnumerable<Room>> GetRoomsAsync() {
    return await _context.Rooms.Include(r => r.Building).ToListAsync();
  }

  public async Task<Room?> GetRoomByIdAsync(string id) {


    return await _context.Rooms
      .Include(r => r.Building)
      .Include(r => r.Computers)
      .ThenInclude(c => c.Peripherals)
      .Include(r => r.NetworkDevices)
      .FirstOrDefaultAsync(r => r.Id == id);
  }

  public async Task<Room> CreateRoomAsync(CreateRoomDto dto) {
    if (!await _context.Buildings.AnyAsync(b => b.Id == dto.BuildingId)) {
      throw new ArgumentException("Building not found");
    }

    var room = new Room {
      BuildingId = dto.BuildingId,
      Name = dto.Name,
      Floor = dto.Floor
    };
    _context.Rooms.Add(room);
    await _context.SaveChangesAsync();
    return room;
  }

  public async Task<Room?> UpdateRoomAsync(string id, UpdateRoomDto dto) {
    var room = await _context.Rooms.FindAsync(id);
    if (room == null)
      return null;

    if (dto.Name != null)
      room.Name = dto.Name;
    if (dto.Floor != null)
      room.Floor = dto.Floor;

    room.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return room;
  }

  public async Task<bool> DeleteRoomAsync(string id) {
    var room = await _context.Rooms.FindAsync(id);
    if (room == null)
      return false;

    _context.Rooms.Remove(room);
    await _context.SaveChangesAsync();
    return true;
  }
}
