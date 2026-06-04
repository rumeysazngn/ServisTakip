using ServisTakip.Domain.Dtos;

namespace ServisTakip.Application.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<UserListDto>> GetAllAsync();
    Task<IEnumerable<UserListDto>> GetByRoleNameAsync(string roleName);
    Task<UserListDto?> GetByIdAsync(int id);
}