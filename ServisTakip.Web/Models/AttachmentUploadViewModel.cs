using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class AttachmentUploadViewModel
{
    public int? ServiceRecordId { get; set; }
    public int? WorkOrderId { get; set; }

    public string RelatedTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dosya seçimi zorunludur.")]
    public IFormFile? File { get; set; }
}