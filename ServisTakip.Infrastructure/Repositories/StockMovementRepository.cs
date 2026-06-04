using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public StockMovementRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<StockMovementListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                sm.Id,
                sm.PartId,
                p.PartCode,
                p.Name AS PartName,
                sm.MovementType,
                sm.Quantity,
                sm.WorkOrderId,
                sr.ServiceNumber,
                sm.Description,
                sm.CreatedByUserId,
                u.FullName AS CreatedByUserName,
                sm.CreatedAt
            FROM StockMovements sm
            INNER JOIN Parts p ON sm.PartId = p.Id
            INNER JOIN Users u ON sm.CreatedByUserId = u.Id
            LEFT JOIN WorkOrders wo ON sm.WorkOrderId = wo.Id
            LEFT JOIN ServiceRecords sr ON wo.ServiceRecordId = sr.Id
            ORDER BY sm.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<StockMovementListDto>(sql);
    }

    public async Task<IEnumerable<StockMovementListDto>> GetByPartIdAsync(int partId)
    {
        const string sql = @"
            SELECT
                sm.Id,
                sm.PartId,
                p.PartCode,
                p.Name AS PartName,
                sm.MovementType,
                sm.Quantity,
                sm.WorkOrderId,
                sr.ServiceNumber,
                sm.Description,
                sm.CreatedByUserId,
                u.FullName AS CreatedByUserName,
                sm.CreatedAt
            FROM StockMovements sm
            INNER JOIN Parts p ON sm.PartId = p.Id
            INNER JOIN Users u ON sm.CreatedByUserId = u.Id
            LEFT JOIN WorkOrders wo ON sm.WorkOrderId = wo.Id
            LEFT JOIN ServiceRecords sr ON wo.ServiceRecordId = sr.Id
            WHERE sm.PartId = @PartId
            ORDER BY sm.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<StockMovementListDto>(sql, new { PartId = partId });
    }

    public async Task<StockMovement?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                Id,
                PartId,
                MovementType,
                Quantity,
                WorkOrderId,
                Description,
                CreatedByUserId,
                CreatedAt
            FROM StockMovements
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<StockMovement>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(StockMovement stockMovement)
    {
        const string sql = @"
            INSERT INTO StockMovements
            (
                PartId,
                MovementType,
                Quantity,
                WorkOrderId,
                Description,
                CreatedByUserId,
                CreatedAt
            )
            VALUES
            (
                @PartId,
                @MovementType,
                @Quantity,
                @WorkOrderId,
                @Description,
                @CreatedByUserId,
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, stockMovement);
    }
}