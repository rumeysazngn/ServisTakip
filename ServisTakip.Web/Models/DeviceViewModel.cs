using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class DeviceViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Müşteri seçimi zorunludur.")]
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka seçimi zorunludur.")]
    public int BrandId { get; set; }

    public string BrandName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model seçimi zorunludur.")]
    public int ModelId { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime? WarrantyEndDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<CustomerViewModel> Customers { get; set; } = new();
    public List<BrandViewModel> Brands { get; set; } = new();
    public List<DeviceModelViewModel> DeviceModels { get; set; } = new();
}