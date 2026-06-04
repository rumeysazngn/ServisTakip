namespace ServisTakip.Domain.Dtos;

public class WorkOrderPartCreateRequest
{
    public int WorkOrderId { get; set; }
    public int PartId { get; set; }
    public int Quantity { get; set; }
    public int CreatedByUserId { get; set; }
}