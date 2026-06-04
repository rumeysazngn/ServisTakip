namespace ServisTakip.Domain.Entities;

public class ServiceStatusHistory
{
    public int Id { get; set; }
    public int ServiceRecordId { get; set; }
    public int? OldStatusId { get; set; }
    public int NewStatusId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }
}