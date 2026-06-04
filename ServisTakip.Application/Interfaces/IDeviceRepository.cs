using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IDeviceRepository
{
    Task<IEnumerable<DeviceListDto>> GetAllAsync();
    Task<IEnumerable<DeviceListDto>> GetByCustomerIdAsync(int customerId);
    Task<Device?> GetByIdAsync(int id);
    Task<int> CreateAsync(Device device);
    Task<bool> UpdateAsync(Device device);
    Task<bool> DeleteAsync(int id);
}