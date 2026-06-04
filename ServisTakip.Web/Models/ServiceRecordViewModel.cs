using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class ServiceRecordViewModel
{
    public int Id { get; set; }

    public string ServiceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Müşteri seçimi zorunludur.")]
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cihaz seçimi zorunludur.")]
    public int DeviceId { get; set; }

    public string BrandName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }

    [Required(ErrorMessage = "Arıza açıklaması zorunludur.")]
    public string FaultDescription { get; set; } = string.Empty;

    public string Priority { get; set; } = "Normal";

    public int StatusId { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public DateTime ReceivedDate { get; set; }

    public DateTime? EstimatedDeliveryDate { get; set; }

    public DateTime? ActualDeliveryDate { get; set; }

    public int CreatedByUserId { get; set; }

    public string CreatedByUserName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<CustomerViewModel> Customers { get; set; } = new();
    public List<DeviceViewModel> Devices { get; set; } = new();
    public List<ServiceStatusViewModel> Statuses { get; set; } = new();
}