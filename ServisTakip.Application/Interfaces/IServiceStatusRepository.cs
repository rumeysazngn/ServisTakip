using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IServiceStatusRepository
{
    Task<IEnumerable<ServiceStatus>> GetAllAsync();
    Task<ServiceStatus?> GetByIdAsync(int id);
}