namespace ServisTakip.Domain.Dtos;

public class WorkOrderCreateRequest
{
    public int ServiceRecordId { get; set; }
    public int TechnicianId { get; set; }
    public string? TechnicalNotes { get; set; }
}