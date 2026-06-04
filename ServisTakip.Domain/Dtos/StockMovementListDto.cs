namespace ServisTakip.Domain.Dtos;

public class StockMovementListDto
{
    public int Id { get; set; }

    public int PartId { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;

    public string MovementType { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public int? WorkOrderId { get; set; }
    public string? ServiceNumber { get; set; }

    public string? Description { get; set; }

    public int CreatedByUserId { get; set; }
    public string CreatedByUserName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}