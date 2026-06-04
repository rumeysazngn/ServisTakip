using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class CustomersController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CustomersController(IHttpClientFactory httpClientFactory)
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

    private IActionResult RedirectToLoginIfTokenMissing()
    {
        var token = HttpContext.Session.GetString("JWToken");

        if (string.IsNullOrWhiteSpace(token))
            return RedirectToAction("Login", "Auth");

        return null!;
    }

    public async Task<IActionResult> Index()
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        var client = CreateAuthorizedClient();

        HttpResponseMessage response;

        try
        {
            response = await client.GetAsync("Customers");
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "API sunucusuna bağlanılamadı.";
            return View(new List<CustomerViewModel>());
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Müşteri listesi alınamadı.";
            return View(new List<CustomerViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var customers = JsonSerializer.Deserialize<List<CustomerViewModel>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return View(customers ?? new List<CustomerViewModel>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        return View(new CustomerViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerViewModel model)
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("Customers", content);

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
            ViewBag.Error = "Müşteri eklenemedi.";
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"Customers/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        var json = await response.Content.ReadAsStringAsync();

        var customer = JsonSerializer.Deserialize<CustomerViewModel>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (customer is null)
            return RedirectToAction(nameof(Index));

        return View(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CustomerViewModel model)
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"Customers/{id}", content);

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
            ViewBag.Error = "Müşteri güncellenemedi.";
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var loginCheck = RedirectToLoginIfTokenMissing();

        if (loginCheck is not null)
            return loginCheck;

        var client = CreateAuthorizedClient();

        var response = await client.DeleteAsync($"Customers/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return RedirectToAction(nameof(Index));
    }
}