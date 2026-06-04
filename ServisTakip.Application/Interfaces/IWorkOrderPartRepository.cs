using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IWorkOrderPartRepository
{
    Task<IEnumerable<WorkOrderPartListDto>> GetByWorkOrderIdAsync(int workOrderId);
    Task<WorkOrderPart?> GetByIdAsync(int id);
    Task<int> CreateAsync(WorkOrderPart workOrderPart);
    Task<bool> DeleteAsync(int id);
}