using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class WorkOrderPartViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "İş emri seçimi zorunludur.")]
    public int WorkOrderId { get; set; }

    public string ServiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parça seçimi zorunludur.")]
    public int PartId { get; set; }

    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;

    [Range(1, 9999, ErrorMessage = "Adet en az 1 olmalıdır.")]
    public int Quantity { get; set; } = 1;

    [Range(0, 999999, ErrorMessage = "Birim fiyat geçerli olmalıdır.")]
    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<WorkOrderViewModel> WorkOrders { get; set; } = new();
    public List<PartViewModel> Parts { get; set; } = new();
}