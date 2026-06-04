using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IServiceRecordRepository
{
    Task<IEnumerable<ServiceRecordListDto>> GetAllAsync();
    Task<IEnumerable<ServiceRecordListDto>> GetByStatusIdAsync(int statusId);
    Task<ServiceRecord?> GetByIdAsync(int id);
    Task<int> CreateAsync(ServiceRecord serviceRecord);
    Task<bool> UpdateAsync(ServiceRecord serviceRecord);
    Task<bool> ChangeStatusAsync(int id, int statusId);
    Task<bool> DeleteAsync(int id);
    Task<ServiceStatusNotificationDto?> GetStatusNotificationAsync(int serviceRecordId);
}