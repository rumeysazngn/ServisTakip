using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class InvoicesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public InvoicesController(IHttpClientFactory httpClientFactory)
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

        var records = JsonSerializer.Deserialize<List<ServiceRecordViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<ServiceRecordViewModel>();

        return records
            .Where(x => x.StatusId == 6 || x.StatusName == "Tamamlandı")
            .ToList();
    }

    private async Task FillDropdownsAsync(InvoiceViewModel model, HttpClient client)
    {
        model.ServiceRecords = await GetServiceRecordsAsync(client);
    }

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("Invoices");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<InvoiceViewModel>());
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
            ViewBag.Error = "Fatura listesi alınamadı.";
            return View(new List<InvoiceViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var invoices = JsonSerializer.Deserialize<List<InvoiceViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return View(invoices ?? new List<InvoiceViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var model = new InvoiceViewModel
        {
            InvoiceDate = DateTime.Today,
            VatRate = 20
        };

        await FillDropdownsAsync(model, client);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(InvoiceViewModel model)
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
            vatRate = model.VatRate
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("Invoices/create-from-service", content);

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

            ViewBag.Error =
                $"Fatura oluşturulamadı. StatusCode: {(int)response.StatusCode} - {response.StatusCode}. " +
                $"API cevabı: {errorContent}";

            await FillDropdownsAsync(model, client);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"Invoices/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var invoice = JsonSerializer.Deserialize<InvoiceViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (invoice is null)
            return RedirectToAction(nameof(Index));

        return View(invoice);
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.PatchAsync($"Invoices/{id}/mark-as-paid", null);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.DeleteAsync($"Invoices/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}