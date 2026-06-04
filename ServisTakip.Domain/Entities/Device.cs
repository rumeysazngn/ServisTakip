namespace ServisTakip.Domain.Entities;

public class Device
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int BrandId { get; set; }
    public int ModelId { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime? WarrantyEndDate { get; set; }
    public DateTime CreatedAt { get; set; }
}