using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class ServiceRecordRepository : IServiceRecordRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ServiceRecordRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ServiceRecordListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT 
                sr.Id,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                sr.DeviceId,
                b.Name AS BrandName,
                dm.Name AS ModelName,
                d.SerialNumber,
                sr.FaultDescription,
                sr.Priority,
                sr.StatusId,
                ss.Name AS StatusName,
                sr.ReceivedDate,
                sr.EstimatedDeliveryDate,
                sr.ActualDeliveryDate,
                sr.CreatedByUserId,
                u.FullName AS CreatedByUserName,
                sr.CreatedAt
            FROM ServiceRecords sr
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            INNER JOIN Devices d ON sr.DeviceId = d.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            INNER JOIN ServiceStatuses ss ON sr.StatusId = ss.Id
            INNER JOIN Users u ON sr.CreatedByUserId = u.Id
            ORDER BY sr.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ServiceRecordListDto>(sql);
    }
    public async Task<ServiceStatusNotificationDto?> GetStatusNotificationAsync(int serviceRecordId)
    {
        const string sql = @"
        SELECT
            sr.Id AS ServiceRecordId,
            sr.ServiceNumber,

            c.Id AS CustomerId,
            c.FullName AS CustomerName,
            c.Email AS CustomerEmail,

            d.Id AS DeviceId,
            b.Name AS BrandName,
            dm.Name AS ModelName,
            d.SerialNumber,

            ss.Id AS StatusId,
            ss.Name AS StatusName,

            GETDATE() AS ChangedAt
        FROM ServiceRecords sr
        INNER JOIN Customers c ON sr.CustomerId = c.Id
        INNER JOIN Devices d ON sr.DeviceId = d.Id
        INNER JOIN Brands b ON d.BrandId = b.Id
        INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
        INNER JOIN ServiceStatuses ss ON sr.StatusId = ss.Id
        WHERE sr.Id = @ServiceRecordId";

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<ServiceStatusNotificationDto>(
            sql,
            new { ServiceRecordId = serviceRecordId }
        );
    }

    public async Task<IEnumerable<ServiceRecordListDto>> GetByStatusIdAsync(int statusId)
    {
        const string sql = @"
            SELECT 
                sr.Id,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                sr.DeviceId,
                b.Name AS BrandName,
                dm.Name AS ModelName,
                d.SerialNumber,
                sr.FaultDescription,
                sr.Priority,
                sr.StatusId,
                ss.Name AS StatusName,
                sr.ReceivedDate,
                sr.EstimatedDeliveryDate,
                sr.ActualDeliveryDate,
                sr.CreatedByUserId,
                u.FullName AS CreatedByUserName,
                sr.CreatedAt
            FROM ServiceRecords sr
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            INNER JOIN Devices d ON sr.DeviceId = d.Id
            INNER JOIN Brands b ON d.BrandId = b.Id
            INNER JOIN DeviceModels dm ON d.ModelId = dm.Id
            INNER JOIN ServiceStatuses ss ON sr.StatusId = ss.Id
            INNER JOIN Users u ON sr.CreatedByUserId = u.Id
            WHERE sr.StatusId = @StatusId
            ORDER BY sr.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ServiceRecordListDto>(sql, new { StatusId = statusId });
    }

    public async Task<ServiceRecord?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT 
                Id,
                ServiceNumber,
                CustomerId,
                DeviceId,
                FaultDescription,
                Priority,
                StatusId,
                ReceivedDate,
                EstimatedDeliveryDate,
                ActualDeliveryDate,
                CreatedByUserId,
                CreatedAt
            FROM ServiceRecords
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<ServiceRecord>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(ServiceRecord serviceRecord)
    {
        const string sql = @"
            INSERT INTO ServiceRecords
            (
                ServiceNumber,
                CustomerId,
                DeviceId,
                FaultDescription,
                Priority,
                StatusId,
                ReceivedDate,
                EstimatedDeliveryDate,
                ActualDeliveryDate,
                CreatedByUserId,
                CreatedAt
            )
            VALUES
            (
                @ServiceNumber,
                @CustomerId,
                @DeviceId,
                @FaultDescription,
                @Priority,
                @StatusId,
                GETDATE(),
                @EstimatedDeliveryDate,
                @ActualDeliveryDate,
                @CreatedByUserId,
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, serviceRecord);
    }

    public async Task<bool> UpdateAsync(ServiceRecord serviceRecord)
    {
        const string sql = @"
            UPDATE ServiceRecords
            SET
                CustomerId = @CustomerId,
                DeviceId = @DeviceId,
                FaultDescription = @FaultDescription,
                Priority = @Priority,
                StatusId = @StatusId,
                EstimatedDeliveryDate = @EstimatedDeliveryDate,
                ActualDeliveryDate = @ActualDeliveryDate
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, serviceRecord);
        return affectedRows > 0;
    }

    public async Task<bool> ChangeStatusAsync(int id, int statusId)
    {
        const string sql = @"
            UPDATE ServiceRecords
            SET StatusId = @StatusId
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id, StatusId = statusId });
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE ServiceRecords
            SET StatusId = 9
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}