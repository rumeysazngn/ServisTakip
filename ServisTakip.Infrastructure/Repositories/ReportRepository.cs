using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ReportRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        const string sql = @"
            SELECT
                (SELECT COUNT(*) 
                 FROM Customers 
                 WHERE IsActive = 1) AS TotalCustomers,

                (SELECT COUNT(*) 
                 FROM ServiceRecords) AS TotalServiceRecords,

                (SELECT COUNT(*) 
                 FROM ServiceRecords 
                 WHERE StatusId = 2) AS PendingServiceRecords,

                (SELECT COUNT(*) 
                 FROM ServiceRecords 
                 WHERE StatusId = 4) AS InProgressServiceRecords,

                (SELECT COUNT(*) 
                 FROM ServiceRecords 
                 WHERE StatusId = 6) AS CompletedServiceRecords,

                (SELECT COUNT(*) 
                 FROM ServiceRecords 
                 WHERE StatusId = 5) AS WaitingPartServiceRecords,

                (SELECT COUNT(*) 
                 FROM Parts 
                 WHERE IsActive = 1 
                   AND StockQuantity <= MinimumStockQuantity) AS LowStockParts,

                (SELECT COUNT(*) 
                 FROM Invoices 
                 WHERE PaymentStatus = N'Bekliyor') AS PendingInvoices,

                (SELECT ISNULL(SUM(TotalAmount), 0)
                 FROM Invoices
                 WHERE PaymentStatus = N'Ödendi'
                   AND YEAR(InvoiceDate) = YEAR(GETDATE())
                   AND MONTH(InvoiceDate) = MONTH(GETDATE())) AS MonthlyRevenue;
        ";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<DashboardStatsDto>(sql);
    }
}