using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class PartRepository : IPartRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public PartRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<PartListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                p.Id,
                p.PartCode,
                p.Name,
                p.UnitPrice,
                p.StockQuantity,
                p.MinimumStockLevel,
                p.SupplierId,
                s.Name AS SupplierName,
                p.IsActive
            FROM Parts p
            LEFT JOIN Suppliers s ON p.SupplierId = s.Id
            WHERE p.IsActive = 1
            ORDER BY p.Name";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<PartListDto>(sql);
    }

    public async Task<IEnumerable<PartListDto>> GetLowStockAsync()
    {
        const string sql = @"
            SELECT
                p.Id,
                p.PartCode,
                p.Name,
                p.UnitPrice,
                p.StockQuantity,
                p.MinimumStockLevel,
                p.SupplierId,
                s.Name AS SupplierName,
                p.IsActive
            FROM Parts p
            LEFT JOIN Suppliers s ON p.SupplierId = s.Id
            WHERE p.IsActive = 1
              AND p.StockQuantity <= p.MinimumStockLevel
            ORDER BY p.StockQuantity ASC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<PartListDto>(sql);
    }

    public async Task<Part?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                Id,
                PartCode,
                Name,
                UnitPrice,
                StockQuantity,
                MinimumStockLevel,
                SupplierId,
                IsActive
            FROM Parts
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Part>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Part part)
    {
        const string sql = @"
            INSERT INTO Parts
            (
                PartCode,
                Name,
                UnitPrice,
                StockQuantity,
                MinimumStockLevel,
                SupplierId,
                IsActive
            )
            VALUES
            (
                @PartCode,
                @Name,
                @UnitPrice,
                @StockQuantity,
                @MinimumStockLevel,
                @SupplierId,
                1
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, part);
    }

    public async Task<bool> UpdateAsync(Part part)
    {
        const string sql = @"
            UPDATE Parts
            SET
                PartCode = @PartCode,
                Name = @Name,
                UnitPrice = @UnitPrice,
                StockQuantity = @StockQuantity,
                MinimumStockLevel = @MinimumStockLevel,
                SupplierId = @SupplierId,
                IsActive = @IsActive
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, part);
        return affectedRows > 0;
    }

    public async Task<bool> UpdateStockAsync(int partId, int quantityChange)
    {
        const string sql = @"
            UPDATE Parts
            SET StockQuantity = StockQuantity + @QuantityChange
            WHERE Id = @PartId";

        using var connection = _connectionFactory.CreateConnection();

        var affectedRows = await connection.ExecuteAsync(sql, new
        {
            PartId = partId,
            QuantityChange = quantityChange
        });

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE Parts
            SET IsActive = 0
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}