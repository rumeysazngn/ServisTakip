namespace ServisTakip.Web.Models;

public class ReportsViewModel
{
    public int TotalServiceRecords { get; set; }
    public int WaitingServiceRecords { get; set; }
    public int CompletedServiceRecords { get; set; }
    public int InvoicedServiceRecords { get; set; }

    public int TotalWorkOrders { get; set; }
    public int StartedWorkOrders { get; set; }
    public int CompletedWorkOrders { get; set; }

    public int TotalParts { get; set; }
    public int CriticalStockParts { get; set; }
    public int TotalStockQuantity { get; set; }

    public int TotalInvoices { get; set; }
    public decimal TotalInvoiceAmount { get; set; }
    public decimal PaidInvoiceAmount { get; set; }
    public decimal UnpaidInvoiceAmount { get; set; }

    public List<ServiceRecordViewModel> RecentServiceRecords { get; set; } = new();
    public List<InvoiceViewModel> RecentInvoices { get; set; } = new();
    public List<PartViewModel> CriticalParts { get; set; } = new();
    public List<WorkOrderViewModel> WorkOrders { get; set; } = new();

    public Dictionary<string, int> ServiceStatusCounts { get; set; } = new();
    public Dictionary<string, int> TechnicianWorkload { get; set; } = new();

    public decimal PaidRate
    {
        get
        {
            if (TotalInvoiceAmount <= 0)
                return 0;

            return Math.Round(PaidInvoiceAmount / TotalInvoiceAmount * 100, 1);
        }
    }

    public decimal CompletedServiceRate
    {
        get
        {
            if (TotalServiceRecords <= 0)
                return 0;

            return Math.Round((decimal)CompletedServiceRecords / TotalServiceRecords * 100, 1);
        }
    }

    public decimal CriticalStockRate
    {
        get
        {
            if (TotalParts <= 0)
                return 0;

            return Math.Round((decimal)CriticalStockParts / TotalParts * 100, 1);
        }
    }
}