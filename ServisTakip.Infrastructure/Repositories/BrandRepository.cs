using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class BrandRepository : IBrandRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public BrandRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, Name, IsActive
            FROM Brands
            WHERE IsActive = 1
            ORDER BY Name";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Brand>(sql);
    }

    public async Task<Brand?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, Name, IsActive
            FROM Brands
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Brand>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Brand brand)
    {
        const string sql = @"
            INSERT INTO Brands (Name, IsActive)
            VALUES (@Name, 1);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, brand);
    }

    public async Task<bool> UpdateAsync(Brand brand)
    {
        const string sql = @"
            UPDATE Brands
            SET Name = @Name
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, brand);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE Brands
            SET IsActive = 0
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}