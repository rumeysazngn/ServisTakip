using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IStockMovementRepository
{
    Task<IEnumerable<StockMovementListDto>> GetAllAsync();
    Task<IEnumerable<StockMovementListDto>> GetByPartIdAsync(int partId);
    Task<StockMovement?> GetByIdAsync(int id);
    Task<int> CreateAsync(StockMovement stockMovement);
}