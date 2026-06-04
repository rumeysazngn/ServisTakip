using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class WorkOrderPartRepository : IWorkOrderPartRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public WorkOrderPartRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WorkOrderPartListDto>> GetByWorkOrderIdAsync(int workOrderId)
    {
        const string sql = @"
            SELECT
                wop.Id,
                wop.WorkOrderId,
                wop.PartId,
                p.PartCode,
                p.Name AS PartName,
                wop.Quantity,
                wop.UnitPrice
            FROM WorkOrderParts wop
            INNER JOIN Parts p ON wop.PartId = p.Id
            WHERE wop.WorkOrderId = @WorkOrderId
            ORDER BY wop.Id DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<WorkOrderPartListDto>(sql, new { WorkOrderId = workOrderId });
    }

    public async Task<WorkOrderPart?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                Id,
                WorkOrderId,
                PartId,
                Quantity,
                UnitPrice
            FROM WorkOrderParts
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<WorkOrderPart>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(WorkOrderPart workOrderPart)
    {
        const string sql = @"
            INSERT INTO WorkOrderParts
            (
                WorkOrderId,
                PartId,
                Quantity,
                UnitPrice
            )
            VALUES
            (
                @WorkOrderId,
                @PartId,
                @Quantity,
                @UnitPrice
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, workOrderPart);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            DELETE FROM WorkOrderParts
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}