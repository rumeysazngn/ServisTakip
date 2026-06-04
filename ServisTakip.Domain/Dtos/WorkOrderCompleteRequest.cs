namespace ServisTakip.Domain.Dtos;

public class WorkOrderCompleteRequest
{
    public string TechnicalNotes { get; set; } = string.Empty;
    public decimal LaborCost { get; set; }
    public int ChangedByUserId { get; set; }
    public string? Note { get; set; }
}