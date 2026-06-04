namespace ServisTakip.Domain.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public string MovementType { get; set; } = string.Empty; // Entry / Exit
    public int Quantity { get; set; }
    public int? WorkOrderId { get; set; }
    public string? Description { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}