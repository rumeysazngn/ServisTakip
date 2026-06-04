using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class WorkOrderCompleteViewModel
{
    public int Id { get; set; }

    public string ServiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Teknik not zorunludur.")]
    public string TechnicalNotes { get; set; } = string.Empty;

    [Range(0, 999999, ErrorMessage = "İşçilik tutarı geçerli olmalıdır.")]
    public decimal LaborCost { get; set; }

    public string? Note { get; set; }
}