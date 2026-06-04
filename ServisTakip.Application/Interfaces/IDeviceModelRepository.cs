using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IDeviceModelRepository
{
    Task<IEnumerable<DeviceModel>> GetAllAsync();
    Task<IEnumerable<DeviceModel>> GetByBrandIdAsync(int brandId);
    Task<DeviceModel?> GetByIdAsync(int id);
    Task<int> CreateAsync(DeviceModel model);
    Task<bool> UpdateAsync(DeviceModel model);
    Task<bool> DeleteAsync(int id);
}