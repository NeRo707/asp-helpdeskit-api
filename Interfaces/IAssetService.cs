using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface IAssetService {
  Task<IEnumerable<Computer>> GetComputersAsync();
  Task<Computer?> GetComputerByIdAsync(string id);
  Task<IEnumerable<AssetHistory>?> GetComputerHistoryByIdAsync(string id);
  Task<Computer> CreateComputerAsync(CreateComputerDto dto);
  Task<Computer?> UpdateComputerAsync(string id, UpdateComputerDto dto);
  Task<bool> DeleteComputerAsync(string id);

  Task<IEnumerable<Peripheral>> GetPeripheralsAsync();
  Task<Peripheral?> GetPeripheralByIdAsync(string id);
  Task<Peripheral> CreatePeripheralAsync(CreatePeripheralDto dto);
  Task<Peripheral?> UpdatePeripheralAsync(string id, UpdatePeripheralDto dto);
  Task<bool> DeletePeripheralAsync(string id);

  Task<IEnumerable<NetworkDevice>> GetNetworkDevicesAsync();
  Task<NetworkDevice?> GetNetworkDeviceByIdAsync(string id);
  Task<NetworkDevice> CreateNetworkDeviceAsync(CreateNetworkDeviceDto dto);
  Task<NetworkDevice?> UpdateNetworkDeviceAsync(string id, UpdateNetworkDeviceDto dto);
  Task<bool> DeleteNetworkDeviceAsync(string id);
  Task<bool> ComputerExistsAsync(string computerId);
  Task<IEnumerable<Peripheral>> GetPeripheralsByComputerIdAsync(string computerId);
}
