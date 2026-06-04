using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class WorkOrderPartsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public WorkOrderPartsController(IHttpClientFactory httpClientFactory)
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

    private async Task<List<WorkOrderViewModel>> GetWorkOrdersAsync(HttpClient client)
    {
        var response = await client.GetAsync("WorkOrders");

        if (!response.IsSuccessStatusCode)
            return new List<WorkOrderViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<WorkOrderViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<WorkOrderViewModel>();
    }

    private async Task<List<PartViewModel>> GetPartsAsync(HttpClient client)
    {
        var response = await client.GetAsync("Parts");

        if (!response.IsSuccessStatusCode)
            return new List<PartViewModel>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<PartViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<PartViewModel>();
    }

    private async Task<WorkOrderViewModel?> GetWorkOrderAsync(HttpClient client, int workOrderId)
    {
        var response = await client.GetAsync($"WorkOrders/{workOrderId}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<WorkOrderViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
    }

    private async Task FillDropdownsAsync(WorkOrderPartViewModel model, HttpClient client)
    {
        model.WorkOrders = await GetWorkOrdersAsync(client);
        model.Parts = await GetPartsAsync(client);
    }

    public async Task<IActionResult> Index(int workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        if (workOrderId <= 0)
            return RedirectToAction("Index", "WorkOrders");

        var workOrder = await GetWorkOrderAsync(client, workOrderId);

        if (workOrder is null)
            return RedirectToAction("Index", "WorkOrders");

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync($"WorkOrderParts/by-work-order/{workOrderId}");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            ViewBag.WorkOrder = workOrder;
            return View(new List<WorkOrderPartViewModel>());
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
            ViewBag.Error = "İş emri parçaları alınamadı.";
            ViewBag.WorkOrder = workOrder;
            return View(new List<WorkOrderPartViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var parts = JsonSerializer.Deserialize<List<WorkOrderPartViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        ViewBag.WorkOrder = workOrder;

        return View(parts ?? new List<WorkOrderPartViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create(int workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var model = new WorkOrderPartViewModel
        {
            WorkOrderId = workOrderId,
            Quantity = 1
        };

        if (workOrderId > 0)
        {
            var workOrder = await GetWorkOrderAsync(client, workOrderId);

            if (workOrder is not null)
            {
                model.ServiceNumber = workOrder.ServiceNumber;
                model.CustomerName = workOrder.CustomerName;
                model.DeviceName = $"{workOrder.BrandName} {workOrder.ModelName}";
            }
        }

        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(WorkOrderPartViewModel model)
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
            workOrderId = model.WorkOrderId,
            partId = model.PartId,
            quantity = model.Quantity
            
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("WorkOrderParts", content);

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
            ViewBag.Error = $"Parça eklenemedi. {errorContent}";
            await FillDropdownsAsync(model, client);
            return View(model);
        }

        return RedirectToAction(nameof(Index), new { workOrderId = model.WorkOrderId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.DeleteAsync($"WorkOrderParts/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index), new { workOrderId });
    }
}