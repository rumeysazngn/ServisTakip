namespace ServisTakip.Domain.Dtos;

public class InvoiceListDto
{
    public int Id { get; set; }

    public int ServiceRecordId { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;

    public decimal LaborAmount { get; set; }
    public decimal PartAmount { get; set; }
    public decimal VatRate { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
}