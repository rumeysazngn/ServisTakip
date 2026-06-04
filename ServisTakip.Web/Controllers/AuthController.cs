using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Text;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class AuthController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        var token = HttpContext.Session.GetString("JWToken");

        if (!string.IsNullOrWhiteSpace(token))
            return RedirectToAction("Index", "Dashboard");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("ServisTakipApi");

        var json = JsonSerializer.Serialize(new
        {
            email = model.Email,
            password = model.Password
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("Auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Email veya şifre hatalı.";
            return View(model);
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        var loginResponse = JsonSerializer.Deserialize<LoginResponseViewModel>(
            responseContent,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (loginResponse is null || string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            ViewBag.Error = "Giriş işlemi başarısız.";
            return View(model);
        }

        HttpContext.Session.SetString("JWToken", loginResponse.Token);
        HttpContext.Session.SetString("FullName", loginResponse.FullName);
        HttpContext.Session.SetString("Email", loginResponse.Email);
        HttpContext.Session.SetString("RoleName", loginResponse.RoleName);
        HttpContext.Session.SetInt32("UserId", loginResponse.UserId);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Auth");
    }
}