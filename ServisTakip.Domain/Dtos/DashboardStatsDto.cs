namespace ServisTakip.Domain.Dtos;

public class DashboardStatsDto
{
    public int TotalCustomers { get; set; }
    public int TotalServiceRecords { get; set; }
    public int PendingServiceRecords { get; set; }
    public int InProgressServiceRecords { get; set; }
    public int CompletedServiceRecords { get; set; }
    public int WaitingPartServiceRecords { get; set; }
    public int LowStockParts { get; set; }
    public int PendingInvoices { get; set; }
    public decimal MonthlyRevenue { get; set; }
}