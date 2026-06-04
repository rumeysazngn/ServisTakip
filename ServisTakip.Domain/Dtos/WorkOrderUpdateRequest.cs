namespace ServisTakip.Domain.Dtos;

public class WorkOrderUpdateRequest
{
    public int TechnicianId { get; set; }
    public string? TechnicalNotes { get; set; }
    public decimal LaborCost { get; set; }
    public string Status { get; set; } = "Atandı";
}