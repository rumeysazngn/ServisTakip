using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class ServiceRecordsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ServiceRecordsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateAuthorizedClient()
    {
        var token = HttpContext.Session.GetString("JWToken");

        var client = _httpClientFactory.CreateClient("ServisTakipApi");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    private bool IsTokenMissing()
    {
        var token = HttpContext.Session.GetString("JWToken");
        return string.IsNullOrWhiteSpace(token);
    }

    private async Task<List<CustomerViewModel>> GetCustomersAsync(HttpClient client)
    {
        var response = await client.GetAsync("Customers");

        if (!response.IsSuccessStatusCode)
            return new List<CustomerViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<CustomerViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<CustomerViewModel>();
    }

    private async Task<List<DeviceViewModel>> GetDevicesAsync(HttpClient client)
    {
        var response = await client.GetAsync("Devices");

        if (!response.IsSuccessStatusCode)
            return new List<DeviceViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<DeviceViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<DeviceViewModel>();
    }

    private async Task<List<ServiceStatusViewModel>> GetStatusesAsync(HttpClient client)
    {
        var response = await client.GetAsync("ServiceStatuses");

        if (!response.IsSuccessStatusCode)
            return new List<ServiceStatusViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<ServiceStatusViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<ServiceStatusViewModel>();
    }

    private async Task FillDropdownsAsync(ServiceRecordViewModel model, HttpClient client)
    {
        model.Customers = await GetCustomersAsync(client);
        model.Devices = await GetDevicesAsync(client);
        model.Statuses = await GetStatusesAsync(client);
    }

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("ServiceRecords");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<ServiceRecordViewModel>());
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            return RedirectToAction("Index", "Dashboard");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Servis kayıtları alınamadı.";
            return View(new List<ServiceRecordViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var records = JsonSerializer.Deserialize<List<ServiceRecordViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return View(records ?? new List<ServiceRecordViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var model = new ServiceRecordViewModel
        {
            Priority = "Normal",
            StatusId = 2,
            EstimatedDeliveryDate = DateTime.Today.AddDays(3)
        };

        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ServiceRecordViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var json = JsonSerializer.Serialize(new
        {
            serviceNumber = "",
            customerId = model.CustomerId,
            deviceId = model.DeviceId,
            faultDescription = model.FaultDescription,
            priority = model.Priority,
            statusId = 2,
            estimatedDeliveryDate = model.EstimatedDeliveryDate,
            createdByUserId = userId
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("ServiceRecords", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ViewBag.Error = "Bu işlem için yetkiniz yok.";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Servis kaydı oluşturulamadı. {errorContent}";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"ServiceRecords/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var model = JsonSerializer.Deserialize<ServiceRecordViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (model is null)
            return RedirectToAction(nameof(Index));

        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ServiceRecordViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (id != model.Id)
            return BadRequest();

        var client = CreateAuthorizedClient();

        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        var json = JsonSerializer.Serialize(new
        {
            id = model.Id,
            serviceNumber = model.ServiceNumber,
            customerId = model.CustomerId,
            deviceId = model.DeviceId,
            faultDescription = model.FaultDescription,
            priority = model.Priority,
            statusId = model.StatusId,
            receivedDate = model.ReceivedDate,
            estimatedDeliveryDate = model.EstimatedDeliveryDate,
            actualDeliveryDate = model.ActualDeliveryDate,
            createdByUserId = model.CreatedByUserId,
            createdAt = model.CreatedAt
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"ServiceRecords/{id}", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ViewBag.Error = "Bu işlem için yetkiniz yok.";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Servis kaydı güncellenemedi. {errorContent}";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.DeleteAsync($"ServiceRecords/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}