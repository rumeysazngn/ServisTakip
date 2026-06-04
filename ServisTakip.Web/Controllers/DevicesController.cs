using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class DevicesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DevicesController(IHttpClientFactory httpClientFactory)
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

    private async Task<List<BrandViewModel>> GetBrandsAsync(HttpClient client)
    {
        var response = await client.GetAsync("Brands");

        if (!response.IsSuccessStatusCode)
            return new List<BrandViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<BrandViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<BrandViewModel>();
    }

    private async Task<List<DeviceModelViewModel>> GetDeviceModelsAsync(HttpClient client)
    {
        var response = await client.GetAsync("DeviceModels");

        if (!response.IsSuccessStatusCode)
            return new List<DeviceModelViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<DeviceModelViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<DeviceModelViewModel>();
    }

    private async Task FillDropdownsAsync(DeviceViewModel model, HttpClient client)
    {
        model.Customers = await GetCustomersAsync(client);
        model.Brands = await GetBrandsAsync(client);
        model.DeviceModels = await GetDeviceModelsAsync(client);
    }

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("Devices");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<DeviceViewModel>());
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
            ViewBag.Error = "Cihaz listesi alınamadı.";
            return View(new List<DeviceViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var devices = JsonSerializer.Deserialize<List<DeviceViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return View(devices ?? new List<DeviceViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var model = new DeviceViewModel();
        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DeviceViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        var json = JsonSerializer.Serialize(new
        {
            customerId = model.CustomerId,
            brandId = model.BrandId,
            modelId = model.ModelId,
            serialNumber = model.SerialNumber,
            purchaseDate = model.PurchaseDate,
            warrantyEndDate = model.WarrantyEndDate
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("Devices", content);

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
            ViewBag.Error = "Cihaz eklenemedi.";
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

        var response = await client.GetAsync($"Devices/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var model = JsonSerializer.Deserialize<DeviceViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (model is null)
            return RedirectToAction(nameof(Index));

        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, DeviceViewModel model)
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
            customerId = model.CustomerId,
            brandId = model.BrandId,
            modelId = model.ModelId,
            serialNumber = model.SerialNumber,
            purchaseDate = model.PurchaseDate,
            warrantyEndDate = model.WarrantyEndDate,
            createdAt = model.CreatedAt
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"Devices/{id}", content);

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
            ViewBag.Error = "Cihaz güncellenemedi.";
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

        var response = await client.DeleteAsync($"Devices/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}