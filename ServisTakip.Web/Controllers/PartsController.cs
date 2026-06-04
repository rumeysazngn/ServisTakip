using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class PartsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PartsController(IHttpClientFactory httpClientFactory)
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

    public async Task<IActionResult> Index()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("Parts");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<PartViewModel>());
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
            ViewBag.Error = "Parça listesi alınamadı.";
            return View(new List<PartViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var parts = JsonSerializer.Deserialize<List<PartViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return View(parts ?? new List<PartViewModel>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var model = new PartViewModel
        {
            StockQuantity = 0,
            MinimumStockLevel = 1,
            IsActive = true
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PartViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (string.IsNullOrWhiteSpace(model.PartCode))
            ModelState.AddModelError(nameof(model.PartCode), "Parça kodu zorunludur.");

        if (string.IsNullOrWhiteSpace(model.Name))
            ModelState.AddModelError(nameof(model.Name), "Parça adı zorunludur.");

        if (model.StockQuantity < 0)
            ModelState.AddModelError(nameof(model.StockQuantity), "Stok miktarı negatif olamaz.");

        if (model.UnitPrice < 0)
            ModelState.AddModelError(nameof(model.UnitPrice), "Birim fiyat negatif olamaz.");

        if (model.MinimumStockLevel < 0)
            ModelState.AddModelError(nameof(model.MinimumStockLevel), "Minimum stok negatif olamaz.");

        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();

        var json = JsonSerializer.Serialize(new
        {
            partCode = model.PartCode,
            name = model.Name,
            stockQuantity = model.StockQuantity,
            unitPrice = model.UnitPrice,
            minimumStockLevel = model.MinimumStockLevel,
            isActive = true
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("Parts", content);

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
            ViewBag.Error = $"Parça eklenemedi. {errorContent}";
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

        var response = await client.GetAsync($"Parts/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var model = JsonSerializer.Deserialize<PartViewModel>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (model is null)
            return RedirectToAction(nameof(Index));

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PartViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (id != model.Id)
            return BadRequest();

        if (string.IsNullOrWhiteSpace(model.PartCode))
            ModelState.AddModelError(nameof(model.PartCode), "Parça kodu zorunludur.");

        if (string.IsNullOrWhiteSpace(model.Name))
            ModelState.AddModelError(nameof(model.Name), "Parça adı zorunludur.");

        if (model.StockQuantity < 0)
            ModelState.AddModelError(nameof(model.StockQuantity), "Stok miktarı negatif olamaz.");

        if (model.UnitPrice < 0)
            ModelState.AddModelError(nameof(model.UnitPrice), "Birim fiyat negatif olamaz.");

        if (model.MinimumStockLevel < 0)
            ModelState.AddModelError(nameof(model.MinimumStockLevel), "Minimum stok negatif olamaz.");

        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();

        var json = JsonSerializer.Serialize(new
        {
            id = model.Id,
            partCode = model.PartCode,
            name = model.Name,
            stockQuantity = model.StockQuantity,
            unitPrice = model.UnitPrice,
            minimumStockLevel = model.MinimumStockLevel,
            isActive = model.IsActive,
            createdAt = model.CreatedAt
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"Parts/{id}", content);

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
            ViewBag.Error = $"Parça güncellenemedi. {errorContent}";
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

        var response = await client.DeleteAsync($"Parts/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}