using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IPartRepository
{
    Task<IEnumerable<PartListDto>> GetAllAsync();
    Task<IEnumerable<PartListDto>> GetLowStockAsync();
    Task<Part?> GetByIdAsync(int id);
    Task<int> CreateAsync(Part part);
    Task<bool> UpdateAsync(Part part);
    Task<bool> UpdateStockAsync(int partId, int quantityChange);
    Task<bool> DeleteAsync(int id);
}