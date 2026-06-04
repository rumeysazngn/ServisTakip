using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public AuthRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<AuthUserDto?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT
                u.Id,
                u.RoleId,
                r.Name AS RoleName,
                u.FullName,
                u.Email,
                u.PasswordHash,
                u.IsActive
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.Id
            WHERE u.Email = @Email
              AND u.IsActive = 1";

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<AuthUserDto>(
            sql,
            new { Email = email }
        );
    }
}