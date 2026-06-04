namespace ServisTakip.Domain.Dtos;

public class ServiceStatusNotificationDto
{
    public int ServiceRecordId { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }

    public int DeviceId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }

    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; } = DateTime.Now;
}