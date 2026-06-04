namespace ServisTakip.Web.Models;

public class AttachmentViewModel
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
    public string UploadedByUserName { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; }

    public string FileSizeText
    {
        get
        {
            if (FileSize < 1024)
                return $"{FileSize} B";

            if (FileSize < 1024 * 1024)
                return $"{FileSize / 1024.0:N1} KB";

            return $"{FileSize / 1024.0 / 1024.0:N1} MB";
        }
    }
}