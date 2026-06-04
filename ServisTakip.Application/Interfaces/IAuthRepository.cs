using ServisTakip.Domain.Dtos;

namespace ServisTakip.Application.Interfaces;

public interface IAuthRepository
{
    Task<AuthUserDto?> GetByEmailAsync(string email);
}