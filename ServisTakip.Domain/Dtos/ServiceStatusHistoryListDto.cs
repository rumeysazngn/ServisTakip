namespace ServisTakip.Domain.Dtos;

public class ServiceStatusHistoryListDto
{
    public int Id { get; set; }
    public int ServiceRecordId { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;

    public int? OldStatusId { get; set; }
    public string? OldStatusName { get; set; }

    public int NewStatusId { get; set; }
    public string NewStatusName { get; set; } = string.Empty;

    public int ChangedByUserId { get; set; }
    public string ChangedByUserName { get; set; } = string.Empty;

    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }
}