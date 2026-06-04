using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class DeviceModelRepository : IDeviceModelRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DeviceModelRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<DeviceModel>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, BrandId, Name, IsActive
            FROM DeviceModels
            WHERE IsActive = 1
            ORDER BY Name";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<DeviceModel>(sql);
    }

    public async Task<IEnumerable<DeviceModel>> GetByBrandIdAsync(int brandId)
    {
        const string sql = @"
            SELECT Id, BrandId, Name, IsActive
            FROM DeviceModels
            WHERE IsActive = 1 AND BrandId = @BrandId
            ORDER BY Name";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<DeviceModel>(sql, new { BrandId = brandId });
    }

    public async Task<DeviceModel?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, BrandId, Name, IsActive
            FROM DeviceModels
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<DeviceModel>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(DeviceModel model)
    {
        const string sql = @"
            INSERT INTO DeviceModels (BrandId, Name, IsActive)
            VALUES (@BrandId, @Name, 1);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, model);
    }

    public async Task<bool> UpdateAsync(DeviceModel model)
    {
        const string sql = @"
            UPDATE DeviceModels
            SET 
                BrandId = @BrandId,
                Name = @Name
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, model);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE DeviceModels
            SET IsActive = 0
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}