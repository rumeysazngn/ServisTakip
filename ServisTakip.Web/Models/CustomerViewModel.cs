using System.ComponentModel.DataAnnotations;

namespace ServisTakip.Web.Models;

public class CustomerViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Müşteri tipi zorunludur.")]
    public string CustomerType { get; set; } = "Bireysel";

    [Required(ErrorMessage = "Ad soyad / ünvan zorunludur.")]
    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir email giriniz.")]
    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? TaxNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}