using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DeviceRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<DeviceListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT 
                d.Id,
                d.CustomerId,
                c.FullName AS CustomerName,
                d.BrandId,
                b.Name AS BrandName,
                d.ModelId,
                dm.Name AS ModelName,
                d.SerialNumber,
                d.PurchaseDate,
                d.WarrantyEndDate,
                d.CreatedAt
            FROM Devices d
            INNER JOIN Customers c ON d.CustomerId = c.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            ORDER BY d.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<DeviceListDto>(sql);
    }

    public async Task<IEnumerable<DeviceListDto>> GetByCustomerIdAsync(int customerId)
    {
        const string sql = @"
            SELECT 
                d.Id,
                d.CustomerId,
                c.FullName AS CustomerName,
                d.BrandId,
                b.Name AS BrandName,
                d.ModelId,
                dm.Name AS ModelName,
                d.SerialNumber,
                d.PurchaseDate,
                d.WarrantyEndDate,
                d.CreatedAt
            FROM Devices d
            INNER JOIN Customers c ON d.CustomerId = c.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            WHERE d.CustomerId = @CustomerId
            ORDER BY d.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<DeviceListDto>(sql, new { CustomerId = customerId });
    }

    public async Task<Device?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, CustomerId, BrandId, ModelId, SerialNumber, PurchaseDate, WarrantyEndDate, CreatedAt
            FROM Devices
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Device>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Device device)
    {
        const string sql = @"
            INSERT INTO Devices
            (CustomerId, BrandId, ModelId, SerialNumber, PurchaseDate, WarrantyEndDate, CreatedAt)
            VALUES
            (@CustomerId, @BrandId, @ModelId, @SerialNumber, @PurchaseDate, @WarrantyEndDate, GETDATE());

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, device);
    }

    public async Task<bool> UpdateAsync(Device device)
    {
        const string sql = @"
            UPDATE Devices
            SET 
                CustomerId = @CustomerId,
                BrandId = @BrandId,
                ModelId = @ModelId,
                SerialNumber = @SerialNumber,
                PurchaseDate = @PurchaseDate,
                WarrantyEndDate = @WarrantyEndDate
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, device);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            DELETE FROM Devices
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}