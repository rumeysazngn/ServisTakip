using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class ServiceStatusHistoryRepository : IServiceStatusHistoryRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ServiceStatusHistoryRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ServiceStatusHistoryListDto>> GetByServiceRecordIdAsync(int serviceRecordId)
    {
        const string sql = @"
            SELECT
                h.Id,
                h.ServiceRecordId,
                sr.ServiceNumber,
                h.OldStatusId,
                oldStatus.Name AS OldStatusName,
                h.NewStatusId,
                newStatus.Name AS NewStatusName,
                h.ChangedByUserId,
                u.FullName AS ChangedByUserName,
                h.Note,
                h.ChangedAt
            FROM ServiceStatusHistories h
            INNER JOIN ServiceRecords sr ON h.ServiceRecordId = sr.Id
            LEFT JOIN ServiceStatuses oldStatus ON h.OldStatusId = oldStatus.Id
            INNER JOIN ServiceStatuses newStatus ON h.NewStatusId = newStatus.Id
            INNER JOIN Users u ON h.ChangedByUserId = u.Id
            WHERE h.ServiceRecordId = @ServiceRecordId
            ORDER BY h.ChangedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ServiceStatusHistoryListDto>(
            sql,
            new { ServiceRecordId = serviceRecordId }
        );
    }

    public async Task<int> CreateAsync(ServiceStatusHistory history)
    {
        const string sql = @"
            INSERT INTO ServiceStatusHistories
            (
                ServiceRecordId,
                OldStatusId,
                NewStatusId,
                ChangedByUserId,
                Note,
                ChangedAt
            )
            VALUES
            (
                @ServiceRecordId,
                @OldStatusId,
                @NewStatusId,
                @ChangedByUserId,
                @Note,
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, history);
    }
}