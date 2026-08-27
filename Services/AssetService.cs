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

    await ValidateAndApplyHostnameAsync(computer, dto);
    ApplyComputerFieldUpdates(computer, dto);

    computer.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    return computer;
  }

  private async Task ValidateAndApplyHostnameAsync(Computer computer, UpdateComputerDto dto) {
    if (dto.Hostname == null || dto.Hostname == computer.Hostname)
      return;

    if (await _context.Computers.AnyAsync(c => c.Hostname == dto.Hostname))
      throw new ArgumentException("Hostname already exists");

    computer.Hostname = dto.Hostname;
  }

  private static void ApplyComputerFieldUpdates(Computer computer, UpdateComputerDto dto) {
    computer.RoomId = dto.RoomId ?? computer.RoomId;
    computer.OwnerId = dto.OwnerId ?? computer.OwnerId;
    computer.IpAddress = dto.IpAddress ?? computer.IpAddress;
    computer.MacAddress = dto.MacAddress ?? computer.MacAddress;
    computer.Os = dto.Os ?? computer.Os;
    computer.OsVersion = dto.OsVersion ?? computer.OsVersion;
    computer.Cpu = dto.Cpu ?? computer.Cpu;
    computer.RamGb = dto.RamGb ?? computer.RamGb;
    computer.StorageGb = dto.StorageGb ?? computer.StorageGb;
    computer.PurchaseDate = dto.PurchaseDate ?? computer.PurchaseDate;
    computer.WarrantyEnd = dto.WarrantyEnd ?? computer.WarrantyEnd;
    computer.Status = dto.Status ?? computer.Status;
    computer.Notes = dto.Notes ?? computer.Notes;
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
    return await _context.Peripherals.Include(p => p.Room).Include(p => p.Computer)
      .FirstOrDefaultAsync(p => p.Id == id);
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

    peripheral.ComputerId = dto.ComputerId ?? peripheral.ComputerId;
    peripheral.RoomId = dto.RoomId ?? peripheral.RoomId;
    peripheral.Type = dto.Type ?? peripheral.Type;
    peripheral.Brand = dto.Brand ?? peripheral.Brand;
    peripheral.Model = dto.Model ?? peripheral.Model;
    peripheral.SerialNumber = dto.SerialNumber ?? peripheral.SerialNumber;
    peripheral.PurchaseDate = dto.PurchaseDate ?? peripheral.PurchaseDate;
    peripheral.WarrantyEnd = dto.WarrantyEnd ?? peripheral.WarrantyEnd;
    peripheral.Status = dto.Status ?? peripheral.Status;
    peripheral.Notes = dto.Notes ?? peripheral.Notes;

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

    device.RoomId = dto.RoomId ?? device.RoomId;
    device.Type = dto.Type ?? device.Type;
    device.Hostname = dto.Hostname ?? device.Hostname;
    device.IpAddress = dto.IpAddress ?? device.IpAddress;
    device.MacAddress = dto.MacAddress ?? device.MacAddress;
    device.Brand = dto.Brand ?? device.Brand;
    device.Model = dto.Model ?? device.Model;
    device.SerialNumber = dto.SerialNumber ?? device.SerialNumber;
    device.Ports = dto.Ports ?? device.Ports;
    device.Status = dto.Status ?? device.Status;
    device.PurchaseDate = dto.PurchaseDate ?? device.PurchaseDate;
    device.WarrantyEnd = dto.WarrantyEnd ?? device.WarrantyEnd;
    device.Notes = dto.Notes ?? device.Notes;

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

  public Task<bool> ComputerExistsAsync(string computerId) {
    return _context.Computers.AnyAsync(c => c.Id == computerId);
  }

  public Task<IEnumerable<Peripheral>> GetPeripheralsByComputerIdAsync(string computerId) {
    return _context.Peripherals
      .Where(p => p.ComputerId == computerId)
      .Include(p => p.Room)
      .ToListAsync()
      .ContinueWith(t => (IEnumerable<Peripheral>)t.Result);
  }
}
