namespace ServisTakip.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int ServiceRecordId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal LaborAmount { get; set; }
    public decimal PartAmount { get; set; }
    public decimal VatRate { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = "Bekliyor";
    public DateTime InvoiceDate { get; set; }
}