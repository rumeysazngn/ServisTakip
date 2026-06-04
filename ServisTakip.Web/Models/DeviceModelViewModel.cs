namespace ServisTakip.Web.Models;

public class DeviceModelViewModel
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}