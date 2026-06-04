namespace ServisTakip.Domain.Entities;

public class WorkOrder
{
    public int Id { get; set; }
    public int ServiceRecordId { get; set; }
    public int TechnicianId { get; set; }
    public string? TechnicalNotes { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal LaborCost { get; set; }
    public string Status { get; set; } = "Atandı";
    public DateTime CreatedAt { get; set; }
}