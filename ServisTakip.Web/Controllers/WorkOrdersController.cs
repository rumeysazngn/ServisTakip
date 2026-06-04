using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class WorkOrdersController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public WorkOrdersController(IHttpClientFactory httpClientFactory)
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

    private async Task<List<ServiceRecordViewModel>> GetServiceRecordsAsync(HttpClient client)
    {
        var response = await client.GetAsync("ServiceRecords");

        if (!response.IsSuccessStatusCode)
            return new List<ServiceRecordViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<ServiceRecordViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<ServiceRecordViewModel>();
    }

    private async Task<List<UserViewModel>> GetTechniciansAsync(HttpClient client)
    {
        var response = await client.GetAsync("Users/technicians");

        if (!response.IsSuccessStatusCode)
            return new List<UserViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<UserViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<UserViewModel>();
    }

    private async Task FillDropdownsAsync(WorkOrderViewModel model, HttpClient client)
    {
        var serviceRecords = await GetServiceRecordsAsync(client);

        model.ServiceRecords = serviceRecords
            .Where(x => x.StatusId != 7 && x.StatusId != 8 && x.StatusId != 9)
            .ToList();

        model.Technicians = await GetTechniciansAsync(client);
    }

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("WorkOrders");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<WorkOrderViewModel>());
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
            ViewBag.Error = "İş emirleri alınamadı.";
            return View(new List<WorkOrderViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var workOrders = JsonSerializer.Deserialize<List<WorkOrderViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return View(workOrders ?? new List<WorkOrderViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var model = new WorkOrderViewModel();
        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(WorkOrderViewModel model)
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
            serviceRecordId = model.ServiceRecordId,
            technicianId = model.TechnicianId,
            technicalNotes = model.TechnicalNotes
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("WorkOrders", content);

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
            ViewBag.Error = $"İş emri oluşturulamadı. {errorContent}";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Start(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var json = JsonSerializer.Serialize(new
        {
            newStatusId = 4,
            changedByUserId = userId,
            note = "İş emri arayüzden başlatıldı."
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PatchAsync($"WorkOrders/{id}/start", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Complete(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"WorkOrders/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var workOrder = JsonSerializer.Deserialize<WorkOrderViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (workOrder is null)
            return RedirectToAction(nameof(Index));

        var model = new WorkOrderCompleteViewModel
        {
            Id = workOrder.Id,
            ServiceNumber = workOrder.ServiceNumber,
            CustomerName = workOrder.CustomerName,
            DeviceName = $"{workOrder.BrandName} {workOrder.ModelName}",
            TechnicalNotes = workOrder.TechnicalNotes ?? string.Empty,
            LaborCost = workOrder.LaborCost
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Complete(int id, WorkOrderCompleteViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var json = JsonSerializer.Serialize(new
        {
            technicalNotes = model.TechnicalNotes,
            laborCost = model.LaborCost,
            changedByUserId = userId,
            note = model.Note ?? "İş emri arayüzden tamamlandı."
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PatchAsync($"WorkOrders/{id}/complete", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ViewBag.Error = "Bu işlem için yetkiniz yok.";
            return View(model);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"İş emri tamamlanamadı. {errorContent}";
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

        var response = await client.DeleteAsync($"WorkOrders/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}