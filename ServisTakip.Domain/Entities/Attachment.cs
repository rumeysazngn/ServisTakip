namespace ServisTakip.Domain.Entities;

public class Attachment
{
    public int Id { get; set; }
    public int? ServiceRecordId { get; set; }
    public int? WorkOrderId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public int UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; }
}