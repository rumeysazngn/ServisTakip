using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class InvoiceViewModel
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Servis kaydı seçimi zorunludur.")]
    public int ServiceRecordId { get; set; }

    public string ServiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public decimal LaborAmount { get; set; }
    public decimal PartAmount { get; set; }

    public decimal VatRate { get; set; } = 20;
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; } = "Bekliyor";

    public DateTime? PaidDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsPaid => PaymentStatus == "Ödendi";

    public List<ServiceRecordViewModel> ServiceRecords { get; set; } = new();
}