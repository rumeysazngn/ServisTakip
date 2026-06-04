namespace ServisTakip.Domain.Entities;

public class ServiceRecord
{
    public int Id { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int DeviceId { get; set; }
    public string FaultDescription { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal";
    public int StatusId { get; set; }
    public DateTime ReceivedDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}