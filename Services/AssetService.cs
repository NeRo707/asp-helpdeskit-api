using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskIT.Api.Services;

public class AssetService : IAssetService {
  private readonly AppDbContext _context;

  public AssetService(AppDbContext context) {
    _context = context;
  }

  public async Task<IEnumerable<Computer>> GetComputersAsync() {
    return await _context.Computers.Include(c => c.Room).Include(c => c.Owner).ToListAsync();
  }

  public async Task<Computer?> GetComputerByIdAsync(string id) {
    return await _context.Computers
        .Include(c => c.Room)
        .Include(c => c.Owner)
        .Include(c => c.Peripherals)
        .Include(c => c.Tickets)
        .FirstOrDefaultAsync(c => c.Id == id);
  }

  public async Task<IEnumerable<AssetHistory>?> GetComputerHistoryByIdAsync(string id) {
    var computerExists = await _context.Computers.AnyAsync(c => c.Id == id);
    if (!computerExists)
      return null;

    return await _context.AssetHistories
        .Where(h => h.EntityId == id && h.EntityType == EntityType.COMPUTER)
        .Include(h => h.ChangedBy)
        .OrderByDescending(h => h.ChangedAt)
        .ToListAsync();
  }

  public async Task<Computer> CreateComputerAsync(CreateComputerDto dto) {
    if (await _context.Computers.AnyAsync(c => c.Hostname == dto.Hostname)) {
      throw new ArgumentException("Hostname already exists");
    }

    var computer = new Computer {
      RoomId = dto.RoomId,
      OwnerId = dto.OwnerId,
      Hostname = dto.Hostname,
      IpAddress = dto.IpAddress,
      MacAddress = dto.MacAddress,
      Os = dto.Os,
      OsVersion = dto.OsVersion,
      Cpu = dto.Cpu,
      RamGb = dto.RamGb,
      StorageGb = dto.StorageGb,
      PurchaseDate = dto.PurchaseDate,
      WarrantyEnd = dto.WarrantyEnd,
      Status = dto.Status,
      Notes = dto.Notes
    };
    _context.Computers.Add(computer);
    await _context.SaveChangesAsync();
    return computer;
  }

  public async Task<Computer?> UpdateComputerAsync(string id, UpdateComputerDto dto) {
    var computer = await _context.Computers.FindAsync(id);
    if (computer == null)
      return null;

    if (dto.Hostname != null && dto.Hostname != computer.Hostname) {
      if (await _context.Computers.AnyAsync(c => c.Hostname == dto.Hostname))
        throw new ArgumentException("Hostname already exists");
      computer.Hostname = dto.Hostname;
    }

    if (dto.RoomId != null)
      computer.RoomId = dto.RoomId;
    if (dto.OwnerId != null)
      computer.OwnerId = dto.OwnerId;
    if (dto.IpAddress != null)
      computer.IpAddress = dto.IpAddress;
    if (dto.MacAddress != null)
      computer.MacAddress = dto.MacAddress;
    if (dto.Os != null)
      computer.Os = dto.Os;
    if (dto.OsVersion != null)
      computer.OsVersion = dto.OsVersion;
    if (dto.Cpu != null)
      computer.Cpu = dto.Cpu;
    if (dto.RamGb.HasValue)
      computer.RamGb = dto.RamGb.Value;
    if (dto.StorageGb.HasValue)
      computer.StorageGb = dto.StorageGb.Value;
    if (dto.PurchaseDate.HasValue)
      computer.PurchaseDate = dto.PurchaseDate.Value;
    if (dto.WarrantyEnd.HasValue)
      computer.WarrantyEnd = dto.WarrantyEnd.Value;
    if (dto.Status.HasValue)
      computer.Status = dto.Status.Value;
    if (dto.Notes != null)
      computer.Notes = dto.Notes;

    computer.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return computer;
  }

  public async Task<bool> DeleteComputerAsync(string id) {
    var computer = await _context.Computers.FindAsync(id);
    if (computer == null)
      return false;
    _context.Computers.Remove(computer);
    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<IEnumerable<Peripheral>> GetPeripheralsAsync() {
    return await _context.Peripherals.Include(p => p.Room).Include(p => p.Computer).ToListAsync();
  }

  public async Task<Peripheral?> GetPeripheralByIdAsync(string id) {
    return await _context.Peripherals.Include(p => p.Room).Include(p => p.Computer).FirstOrDefaultAsync(p => p.Id == id);
  }

  public async Task<Peripheral> CreatePeripheralAsync(CreatePeripheralDto dto) {
    var peripheral = new Peripheral {
      ComputerId = dto.ComputerId,
      RoomId = dto.RoomId,
      Type = dto.Type,
      Brand = dto.Brand,
      Model = dto.Model,
      SerialNumber = dto.SerialNumber,
      PurchaseDate = dto.PurchaseDate,
      WarrantyEnd = dto.WarrantyEnd,
      Status = dto.Status,
      Notes = dto.Notes
    };
    _context.Peripherals.Add(peripheral);
    await _context.SaveChangesAsync();
    return peripheral;
  }

  public async Task<Peripheral?> UpdatePeripheralAsync(string id, UpdatePeripheralDto dto) {
    var peripheral = await _context.Peripherals.FindAsync(id);
    if (peripheral == null)
      return null;

    if (dto.ComputerId != null)
      peripheral.ComputerId = dto.ComputerId;
    if (dto.RoomId != null)
      peripheral.RoomId = dto.RoomId;
    if (dto.Type.HasValue)
      peripheral.Type = dto.Type.Value;
    if (dto.Brand != null)
      peripheral.Brand = dto.Brand;
    if (dto.Model != null)
      peripheral.Model = dto.Model;
    if (dto.SerialNumber != null)
      peripheral.SerialNumber = dto.SerialNumber;
    if (dto.PurchaseDate.HasValue)
      peripheral.PurchaseDate = dto.PurchaseDate.Value;
    if (dto.WarrantyEnd.HasValue)
      peripheral.WarrantyEnd = dto.WarrantyEnd.Value;
    if (dto.Status.HasValue)
      peripheral.Status = dto.Status.Value;
    if (dto.Notes != null)
      peripheral.Notes = dto.Notes;

    peripheral.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return peripheral;
  }

  public async Task<bool> DeletePeripheralAsync(string id) {
    var peripheral = await _context.Peripherals.FindAsync(id);
    if (peripheral == null)
      return false;
    _context.Peripherals.Remove(peripheral);
    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<IEnumerable<NetworkDevice>> GetNetworkDevicesAsync() {
    return await _context.NetworkDevices.Include(d => d.Room).ToListAsync();
  }

  public async Task<NetworkDevice?> GetNetworkDeviceByIdAsync(string id) {
    return await _context.NetworkDevices.Include(d => d.Room).FirstOrDefaultAsync(d => d.Id == id);
  }

  public async Task<NetworkDevice> CreateNetworkDeviceAsync(CreateNetworkDeviceDto dto) {
    var device = new NetworkDevice {
      RoomId = dto.RoomId,
      Type = dto.Type,
      Hostname = dto.Hostname,
      IpAddress = dto.IpAddress,
      MacAddress = dto.MacAddress,
      Brand = dto.Brand,
      Model = dto.Model,
      SerialNumber = dto.SerialNumber,
      Ports = dto.Ports,
      Status = dto.Status,
      PurchaseDate = dto.PurchaseDate,
      WarrantyEnd = dto.WarrantyEnd,
      Notes = dto.Notes
    };
    _context.NetworkDevices.Add(device);
    await _context.SaveChangesAsync();
    return device;
  }

  public async Task<NetworkDevice?> UpdateNetworkDeviceAsync(string id, UpdateNetworkDeviceDto dto) {
    var device = await _context.NetworkDevices.FindAsync(id);
    if (device == null)
      return null;

    if (dto.RoomId != null)
      device.RoomId = dto.RoomId;
    if (dto.Type.HasValue)
      device.Type = dto.Type.Value;
    if (dto.Hostname != null)
      device.Hostname = dto.Hostname;
    if (dto.IpAddress != null)
      device.IpAddress = dto.IpAddress;
    if (dto.MacAddress != null)
      device.MacAddress = dto.MacAddress;
    if (dto.Brand != null)
      device.Brand = dto.Brand;
    if (dto.Model != null)
      device.Model = dto.Model;
    if (dto.SerialNumber != null)
      device.SerialNumber = dto.SerialNumber;
    if (dto.Ports.HasValue)
      device.Ports = dto.Ports.Value;
    if (dto.Status.HasValue)
      device.Status = dto.Status.Value;
    if (dto.PurchaseDate.HasValue)
      device.PurchaseDate = dto.PurchaseDate.Value;
    if (dto.WarrantyEnd.HasValue)
      device.WarrantyEnd = dto.WarrantyEnd.Value;
    if (dto.Notes != null)
      device.Notes = dto.Notes;

    device.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return device;
  }

  public async Task<bool> DeleteNetworkDeviceAsync(string id) {
    var device = await _context.NetworkDevices.FindAsync(id);
    if (device == null)
      return false;
    _context.NetworkDevices.Remove(device);
    await _context.SaveChangesAsync();
    return true;
  }
}
