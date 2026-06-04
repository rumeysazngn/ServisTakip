namespace ServisTakip.Domain.Dtos;

public class PartListDto
{
    public int Id { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinimumStockLevel { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public bool IsActive { get; set; }
}