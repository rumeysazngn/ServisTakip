using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UserRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<UserListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                u.Id,
                u.RoleId,
                r.Name AS RoleName,
                u.FullName,
                u.Email,
                u.IsActive,
                u.CreatedAt
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.Id
            WHERE u.IsActive = 1
            ORDER BY u.FullName";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<UserListDto>(sql);
    }

    public async Task<IEnumerable<UserListDto>> GetByRoleNameAsync(string roleName)
    {
        const string sql = @"
            SELECT
                u.Id,
                u.RoleId,
                r.Name AS RoleName,
                u.FullName,
                u.Email,
                u.IsActive,
                u.CreatedAt
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.Id
            WHERE u.IsActive = 1
              AND r.Name = @RoleName
            ORDER BY u.FullName";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<UserListDto>(sql, new { RoleName = roleName });
    }

    public async Task<UserListDto?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                u.Id,
                u.RoleId,
                r.Name AS RoleName,
                u.FullName,
                u.Email,
                u.IsActive,
                u.CreatedAt
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.Id
            WHERE u.Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<UserListDto>(sql, new { Id = id });
    }
}