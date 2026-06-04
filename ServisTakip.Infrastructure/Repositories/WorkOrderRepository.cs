using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class WorkOrderRepository : IWorkOrderRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public WorkOrderRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WorkOrderListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                wo.Id,
                wo.ServiceRecordId,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                sr.DeviceId,
                b.Name AS BrandName,
                dm.Name AS ModelName,
                d.SerialNumber,
                wo.TechnicianId,
                u.FullName AS TechnicianName,
                wo.TechnicalNotes,
                wo.StartedAt,
                wo.CompletedAt,
                wo.LaborCost,
                wo.Status,
                wo.CreatedAt
            FROM WorkOrders wo
            INNER JOIN ServiceRecords sr ON wo.ServiceRecordId = sr.Id
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            INNER JOIN Devices d ON sr.DeviceId = d.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            INNER JOIN Users u ON wo.TechnicianId = u.Id
            ORDER BY wo.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<WorkOrderListDto>(sql);
    }

    public async Task<IEnumerable<WorkOrderListDto>> GetByTechnicianIdAsync(int technicianId)
    {
        const string sql = @"
            SELECT
                wo.Id,
                wo.ServiceRecordId,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                sr.DeviceId,
                b.Name AS BrandName,
                dm.Name AS ModelName,
                d.SerialNumber,
                wo.TechnicianId,
                u.FullName AS TechnicianName,
                wo.TechnicalNotes,
                wo.StartedAt,
                wo.CompletedAt,
                wo.LaborCost,
                wo.Status,
                wo.CreatedAt
            FROM WorkOrders wo
            INNER JOIN ServiceRecords sr ON wo.ServiceRecordId = sr.Id
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            INNER JOIN Devices d ON sr.DeviceId = d.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            INNER JOIN Users u ON wo.TechnicianId = u.Id
            WHERE wo.TechnicianId = @TechnicianId
            ORDER BY wo.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<WorkOrderListDto>(sql, new { TechnicianId = technicianId });
    }

    public async Task<WorkOrder?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT 
                Id,
                ServiceRecordId,
                TechnicianId,
                TechnicalNotes,
                StartedAt,
                CompletedAt,
                LaborCost,
                Status,
                CreatedAt
            FROM WorkOrders
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<WorkOrder>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(WorkOrder workOrder)
    {
        const string sql = @"
            INSERT INTO WorkOrders
            (
                ServiceRecordId,
                TechnicianId,
                TechnicalNotes,
                StartedAt,
                CompletedAt,
                LaborCost,
                Status,
                CreatedAt
            )
            VALUES
            (
                @ServiceRecordId,
                @TechnicianId,
                @TechnicalNotes,
                NULL,
                NULL,
                0,
                'Atandı',
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, workOrder);
    }

    public async Task<bool> UpdateAsync(WorkOrder workOrder)
    {
        const string sql = @"
            UPDATE WorkOrders
            SET
                TechnicianId = @TechnicianId,
                TechnicalNotes = @TechnicalNotes,
                LaborCost = @LaborCost,
                Status = @Status
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, workOrder);
        return affectedRows > 0;
    }

    public async Task<bool> StartAsync(int id)
    {
        const string sql = @"
            UPDATE WorkOrders
            SET
                Status = 'Başlandı',
                StartedAt = ISNULL(StartedAt, GETDATE())
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<bool> CompleteAsync(int id, string technicalNotes, decimal laborCost)
    {
        const string sql = @"
            UPDATE WorkOrders
            SET
                TechnicalNotes = @TechnicalNotes,
                LaborCost = @LaborCost,
                Status = 'Tamamlandı',
                CompletedAt = GETDATE()
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();

        var affectedRows = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            TechnicalNotes = technicalNotes,
            LaborCost = laborCost
        });

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            DELETE FROM WorkOrders
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}