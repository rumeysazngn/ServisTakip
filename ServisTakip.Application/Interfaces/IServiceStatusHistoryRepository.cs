using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IServiceStatusHistoryRepository
{
    Task<IEnumerable<ServiceStatusHistoryListDto>> GetByServiceRecordIdAsync(int serviceRecordId);
    Task<int> CreateAsync(ServiceStatusHistory history);
}