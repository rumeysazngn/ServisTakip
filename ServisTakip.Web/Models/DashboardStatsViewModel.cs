namespace ServisTakip.Web.Models;

public class DashboardStatsViewModel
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