using System.Net.Http.Json;
using ServisTakip.Domain.Dtos;

namespace ServisTakip.Api.Services;

public class N8nNotificationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<N8nNotificationService> _logger;

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Teknisyene Atandı",
        "Devam Ediyor",
        "Tamamlandı",
        "Teslim Edildi"
    };

    public N8nNotificationService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<N8nNotificationService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendServiceStatusChangedAsync(ServiceStatusNotificationDto notification)
    {
        var enabled = _configuration.GetValue<bool>("N8n:Enabled");

        if (!enabled)
            return;

        if (!AllowedStatuses.Contains(notification.StatusName))
            return;

        if (string.IsNullOrWhiteSpace(notification.CustomerEmail))
        {
            _logger.LogWarning(
                "Müşteri email adresi boş olduğu için n8n bildirimi gönderilmedi. ServiceRecordId: {ServiceRecordId}",
                notification.ServiceRecordId);

            return;
        }

        var webhookUrl = _configuration["N8n:ServiceStatusWebhookUrl"];

        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            _logger.LogWarning("n8n webhook url tanımlı değil.");
            return;
        }

        var deviceName = $"{notification.BrandName} {notification.ModelName}".Trim();

        var message = CreateCustomerMessage(notification.CustomerName, notification.ServiceNumber, notification.StatusName, deviceName);

        var payload = new
        {
            eventType = "ServiceStatusChanged",
            serviceRecordId = notification.ServiceRecordId,
            serviceNumber = notification.ServiceNumber,

            customerId = notification.CustomerId,
            customerName = notification.CustomerName,
            customerEmail = notification.CustomerEmail,

            deviceId = notification.DeviceId,
            deviceName,
            serialNumber = notification.SerialNumber,

            statusId = notification.StatusId,
            statusName = notification.StatusName,
            changedAt = notification.ChangedAt,

            subject = $"Servis Durumu Güncellendi - {notification.ServiceNumber}",
            message
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(webhookUrl, payload);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "n8n webhook başarısız döndü. StatusCode: {StatusCode}",
                    response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "n8n webhook gönderimi sırasında hata oluştu.");
        }
    }

    private static string CreateCustomerMessage(
        string customerName,
        string serviceNumber,
        string statusName,
        string deviceName)
    {
        return statusName switch
        {
            "Teknisyene Atandı" =>
                $"Sayın {customerName},\n\n{serviceNumber} numaralı servis kaydınız teknisyenimize atanmıştır.\nCihaz: {deviceName}\n\nServis süreciniz başlamıştır.",

            "Devam Ediyor" =>
                $"Sayın {customerName},\n\n{serviceNumber} numaralı servis kaydınız üzerinde teknik işlem devam etmektedir.\nCihaz: {deviceName}\n\nSüreç tamamlandığında tekrar bilgilendirileceksiniz.",

            "Tamamlandı" =>
                $"Sayın {customerName},\n\n{serviceNumber} numaralı servis kaydınız tamamlanmıştır.\nCihaz: {deviceName}\n\nTeslimat veya faturalama süreci için sizinle iletişime geçilecektir.",

            "Teslim Edildi" =>
                $"Sayın {customerName},\n\n{serviceNumber} numaralı servis kaydınıza ait cihaz teslim edilmiştir.\nCihaz: {deviceName}\n\nBizi tercih ettiğiniz için teşekkür ederiz.",

            _ =>
                $"Sayın {customerName},\n\n{serviceNumber} numaralı servis kaydınızın durumu güncellendi.\nYeni durum: {statusName}"
        };
    }
}