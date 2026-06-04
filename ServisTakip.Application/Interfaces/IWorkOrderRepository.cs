using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IWorkOrderRepository
{
    Task<IEnumerable<WorkOrderListDto>> GetAllAsync();
    Task<IEnumerable<WorkOrderListDto>> GetByTechnicianIdAsync(int technicianId);
    Task<WorkOrder?> GetByIdAsync(int id);
    Task<int> CreateAsync(WorkOrder workOrder);
    Task<bool> UpdateAsync(WorkOrder workOrder);
    Task<bool> StartAsync(int id);
    Task<bool> CompleteAsync(int id, string technicalNotes, decimal laborCost);
    Task<bool> DeleteAsync(int id);
}