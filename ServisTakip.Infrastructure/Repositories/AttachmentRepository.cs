using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class AttachmentRepository : IAttachmentRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public AttachmentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<AttachmentListDto>> GetByServiceRecordIdAsync(int serviceRecordId)
    {
        const string sql = @"
            SELECT
                a.Id,
                a.ServiceRecordId,
                a.WorkOrderId,
                a.FileName,
                a.OriginalFileName,
                a.FilePath,
                a.FilePath AS FileUrl,
                a.ContentType,
                a.FileSize,
                a.UploadedByUserId,
                u.FullName AS UploadedByUserName,
                a.UploadedAt
            FROM Attachments a
            INNER JOIN Users u ON a.UploadedByUserId = u.Id
            WHERE a.ServiceRecordId = @ServiceRecordId
            ORDER BY a.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<AttachmentListDto>(sql, new { ServiceRecordId = serviceRecordId });
    }

    public async Task<IEnumerable<AttachmentListDto>> GetByWorkOrderIdAsync(int workOrderId)
    {
        const string sql = @"
            SELECT
                a.Id,
                a.ServiceRecordId,
                a.WorkOrderId,
                a.FileName,
                a.OriginalFileName,
                a.FilePath,
                a.FilePath AS FileUrl,
                a.ContentType,
                a.FileSize,
                a.UploadedByUserId,
                u.FullName AS UploadedByUserName,
                a.UploadedAt
            FROM Attachments a
            INNER JOIN Users u ON a.UploadedByUserId = u.Id
            WHERE a.WorkOrderId = @WorkOrderId
            ORDER BY a.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<AttachmentListDto>(sql, new { WorkOrderId = workOrderId });
    }

    public async Task<Attachment?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                Id,
                ServiceRecordId,
                WorkOrderId,
                FileName,
                OriginalFileName,
                FilePath,
                ContentType,
                FileSize,
                UploadedByUserId,
                UploadedAt
            FROM Attachments
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Attachment>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Attachment attachment)
    {
        const string sql = @"
            INSERT INTO Attachments
            (
                ServiceRecordId,
                WorkOrderId,
                FileName,
                OriginalFileName,
                FilePath,
                ContentType,
                FileSize,
                UploadedByUserId,
                UploadedAt
            )
            VALUES
            (
                @ServiceRecordId,
                @WorkOrderId,
                @FileName,
                @OriginalFileName,
                @FilePath,
                @ContentType,
                @FileSize,
                @UploadedByUserId,
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, attachment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            DELETE FROM Attachments
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}