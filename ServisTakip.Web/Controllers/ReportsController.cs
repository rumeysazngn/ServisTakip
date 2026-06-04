using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class ReportsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ReportsController(IHttpClientFactory httpClientFactory)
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

    private async Task<List<T>> GetListAsync<T>(HttpClient client, string endpoint)
    {
        var response = await client.GetAsync(endpoint);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return new List<T>();
        }

        if (!response.IsSuccessStatusCode)
            return new List<T>();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<T>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<T>();
    }

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        try
        {
            var serviceRecords = await GetListAsync<ServiceRecordViewModel>(client, "ServiceRecords");
            var workOrders = await GetListAsync<WorkOrderViewModel>(client, "WorkOrders");
            var invoices = await GetListAsync<InvoiceViewModel>(client, "Invoices");
            var parts = await GetListAsync<PartViewModel>(client, "Parts");

            var model = new ReportsViewModel
            {
                TotalServiceRecords = serviceRecords.Count,
                WaitingServiceRecords = serviceRecords.Count(x =>
                    x.StatusName == "Yeni Kayıt" ||
                    x.StatusName == "Beklemede" ||
                    x.StatusName == "Teknisyene Atandı" ||
                    x.StatusName == "Devam Ediyor" ||
                    x.StatusName == "Parça Bekleniyor"),

                CompletedServiceRecords = serviceRecords.Count(x =>
                    x.StatusId == 6 ||
                    x.StatusName == "Tamamlandı"),

                InvoicedServiceRecords = serviceRecords.Count(x =>
                    x.StatusId == 7 ||
                    x.StatusName == "Faturalandı"),

                TotalWorkOrders = workOrders.Count,
                StartedWorkOrders = workOrders.Count(x => x.Status == "Başlandı"),
                CompletedWorkOrders = workOrders.Count(x => x.Status == "Tamamlandı"),

                TotalParts = parts.Count,
                CriticalStockParts = parts.Count(x => x.StockQuantity <= x.MinimumStockLevel),
                TotalStockQuantity = parts.Sum(x => x.StockQuantity),

                TotalInvoices = invoices.Count,
                TotalInvoiceAmount = invoices.Sum(x => x.TotalAmount),
                PaidInvoiceAmount = invoices.Where(x => x.IsPaid).Sum(x => x.TotalAmount),
                UnpaidInvoiceAmount = invoices.Where(x => !x.IsPaid).Sum(x => x.TotalAmount),

                RecentServiceRecords = serviceRecords
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(6)
                    .ToList(),

                RecentInvoices = invoices
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(6)
                    .ToList(),

                CriticalParts = parts
                    .Where(x => x.StockQuantity <= x.MinimumStockLevel)
                    .OrderBy(x => x.StockQuantity)
                    .Take(6)
                    .ToList(),

                WorkOrders = workOrders,

                ServiceStatusCounts = serviceRecords
                    .GroupBy(x => string.IsNullOrWhiteSpace(x.StatusName) ? "Bilinmiyor" : x.StatusName)
                    .ToDictionary(x => x.Key, x => x.Count()),

                TechnicianWorkload = workOrders
                    .Where(x => !string.IsNullOrWhiteSpace(x.TechnicianName))
                    .GroupBy(x => x.TechnicianName)
                    .ToDictionary(x => x.Key, x => x.Count())
            };

            return View(model);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new ReportsViewModel());
        }
    }
}