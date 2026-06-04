namespace ServisTakip.Domain.Dtos;

public class InvoiceCreateRequest
{
    public int ServiceRecordId { get; set; }
    public decimal VatRate { get; set; } = 20;
}