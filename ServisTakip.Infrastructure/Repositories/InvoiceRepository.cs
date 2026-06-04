using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public InvoiceRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<InvoiceListDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                i.Id,
                i.ServiceRecordId,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                i.InvoiceNumber,
                i.LaborAmount,
                i.PartAmount,
                i.VatRate,
                i.VatAmount,
                i.TotalAmount,
                i.PaymentStatus,
                i.InvoiceDate
            FROM Invoices i
            INNER JOIN ServiceRecords sr ON i.ServiceRecordId = sr.Id
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            ORDER BY i.InvoiceDate DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<InvoiceListDto>(sql);
    }

    public async Task<IEnumerable<InvoiceListDto>> GetByPaymentStatusAsync(string paymentStatus)
    {
        const string sql = @"
            SELECT
                i.Id,
                i.ServiceRecordId,
                sr.ServiceNumber,
                sr.CustomerId,
                c.FullName AS CustomerName,
                i.InvoiceNumber,
                i.LaborAmount,
                i.PartAmount,
                i.VatRate,
                i.VatAmount,
                i.TotalAmount,
                i.PaymentStatus,
                i.InvoiceDate
            FROM Invoices i
            INNER JOIN ServiceRecords sr ON i.ServiceRecordId = sr.Id
            INNER JOIN Customers c ON sr.CustomerId = c.Id
            WHERE i.PaymentStatus = @PaymentStatus
            ORDER BY i.InvoiceDate DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<InvoiceListDto>(sql, new { PaymentStatus = paymentStatus });
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                Id,
                ServiceRecordId,
                InvoiceNumber,
                LaborAmount,
                PartAmount,
                VatRate,
                VatAmount,
                TotalAmount,
                PaymentStatus,
                InvoiceDate
            FROM Invoices
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Invoice>(sql, new { Id = id });
    }

    public async Task<Invoice?> GetByServiceRecordIdAsync(int serviceRecordId)
    {
        const string sql = @"
            SELECT
                Id,
                ServiceRecordId,
                InvoiceNumber,
                LaborAmount,
                PartAmount,
                VatRate,
                VatAmount,
                TotalAmount,
                PaymentStatus,
                InvoiceDate
            FROM Invoices
            WHERE ServiceRecordId = @ServiceRecordId";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Invoice>(sql, new { ServiceRecordId = serviceRecordId });
    }

    public async Task<int> CreateAsync(Invoice invoice)
    {
        const string sql = @"
            INSERT INTO Invoices
            (
                ServiceRecordId,
                InvoiceNumber,
                LaborAmount,
                PartAmount,
                VatRate,
                VatAmount,
                TotalAmount,
                PaymentStatus,
                InvoiceDate
            )
            VALUES
            (
                @ServiceRecordId,
                @InvoiceNumber,
                @LaborAmount,
                @PartAmount,
                @VatRate,
                @VatAmount,
                @TotalAmount,
                @PaymentStatus,
                GETDATE()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, invoice);
    }

    public async Task<bool> MarkAsPaidAsync(int id)
    {
        const string sql = @"
            UPDATE Invoices
            SET PaymentStatus = 'Ödendi'
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            DELETE FROM Invoices
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<decimal> GetLaborAmountByServiceRecordIdAsync(int serviceRecordId)
    {
        const string sql = @"
            SELECT ISNULL(SUM(LaborCost), 0)
            FROM WorkOrders
            WHERE ServiceRecordId = @ServiceRecordId";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<decimal>(sql, new { ServiceRecordId = serviceRecordId });
    }

    public async Task<decimal> GetPartAmountByServiceRecordIdAsync(int serviceRecordId)
    {
        const string sql = @"
            SELECT ISNULL(SUM(wop.Quantity * wop.UnitPrice), 0)
            FROM WorkOrderParts wop
            INNER JOIN WorkOrders wo ON wop.WorkOrderId = wo.Id
            WHERE wo.ServiceRecordId = @ServiceRecordId";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<decimal>(sql, new { ServiceRecordId = serviceRecordId });
    }
}