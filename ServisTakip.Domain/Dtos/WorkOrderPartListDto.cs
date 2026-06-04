namespace ServisTakip.Domain.Dtos;

public class WorkOrderPartListDto
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }
    public int PartId { get; set; }

    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal TotalPrice => Quantity * UnitPrice;
}