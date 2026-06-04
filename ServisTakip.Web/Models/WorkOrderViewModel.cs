using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class WorkOrderViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Servis kaydı seçimi zorunludur.")]
    public int ServiceRecordId { get; set; }

    public string ServiceNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public int DeviceId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }

    [Required(ErrorMessage = "Teknisyen seçimi zorunludur.")]
    public int TechnicianId { get; set; }

    public string TechnicianName { get; set; } = string.Empty;

    public string? TechnicalNotes { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal LaborCost { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<ServiceRecordViewModel> ServiceRecords { get; set; } = new();
    public List<UserViewModel> Technicians { get; set; } = new();
}