namespace ServisTakip.Domain.Dtos;

public class StockMovementCreateRequest
{
    public int PartId { get; set; }
    public string MovementType { get; set; } = string.Empty; // Entry / Exit
    public int Quantity { get; set; }
    public int? WorkOrderId { get; set; }
    public string? Description { get; set; }
    public int CreatedByUserId { get; set; }
}