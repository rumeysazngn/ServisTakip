using Microsoft.AspNetCore.Mvc;
using ServisTakip.Web.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ServisTakip.Web.Controllers;

public class AttachmentsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public AttachmentsController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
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

    private string GetApiRootUrl()
    {
        var baseUrl = _configuration["ApiSettings:BaseUrl"] ?? string.Empty;

        // https://localhost:7130/api/ -> https://localhost:7130
        return baseUrl
            .Replace("/api/", "")
            .TrimEnd('/');
    }

    public async Task<IActionResult> ByServiceRecord(int serviceRecordId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"Attachments/by-service-record/{serviceRecordId}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            return RedirectToAction("Index", "Dashboard");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Dosyalar alınamadı.";
            ViewBag.ApiRootUrl = GetApiRootUrl();
            ViewBag.ServiceRecordId = serviceRecordId;
            ViewBag.WorkOrderId = null;
            return View("Index", new List<AttachmentViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var attachments = JsonSerializer.Deserialize<List<AttachmentViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<AttachmentViewModel>();

        ViewBag.ApiRootUrl = GetApiRootUrl();
        ViewBag.ServiceRecordId = serviceRecordId;
        ViewBag.WorkOrderId = null;

        return View("Index", attachments);
    }

    public async Task<IActionResult> ByWorkOrder(int workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.GetAsync($"Attachments/by-work-order/{workOrderId}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            return RedirectToAction("Index", "Dashboard");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Dosyalar alınamadı.";
            ViewBag.ApiRootUrl = GetApiRootUrl();
            ViewBag.ServiceRecordId = null;
            ViewBag.WorkOrderId = workOrderId;
            return View("Index", new List<AttachmentViewModel>());
        }

        var json = await response.Content.ReadAsStringAsync();

        var attachments = JsonSerializer.Deserialize<List<AttachmentViewModel>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<AttachmentViewModel>();

        ViewBag.ApiRootUrl = GetApiRootUrl();
        ViewBag.ServiceRecordId = null;
        ViewBag.WorkOrderId = workOrderId;

        return View("Index", attachments);
    }

    [HttpGet]
    public IActionResult Upload(int? serviceRecordId, int? workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (serviceRecordId is null && workOrderId is null)
            return RedirectToAction("Index", "Dashboard");

        var model = new AttachmentUploadViewModel
        {
            ServiceRecordId = serviceRecordId,
            WorkOrderId = workOrderId,
            RelatedTitle = serviceRecordId.HasValue
                ? $"Servis Kaydı #{serviceRecordId.Value}"
                : $"İş Emri #{workOrderId!.Value}"
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(AttachmentUploadViewModel model)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        if (model.ServiceRecordId is null && model.WorkOrderId is null)
            return RedirectToAction("Index", "Dashboard");

        if (model.File is null || model.File.Length == 0)
        {
            ModelState.AddModelError(nameof(model.File), "Dosya seçimi zorunludur.");
            return View(model);
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
        var extension = Path.GetExtension(model.File.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(model.File), "Sadece jpg, jpeg, png, webp veya pdf yükleyebilirsiniz.");
            return View(model);
        }

        var client = CreateAuthorizedClient();

        using var form = new MultipartFormDataContent();

        using var stream = model.File.OpenReadStream();
        using var fileContent = new StreamContent(stream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(model.File.ContentType);

        form.Add(fileContent, "file", model.File.FileName);

        if (model.ServiceRecordId.HasValue)
            form.Add(new StringContent(model.ServiceRecordId.Value.ToString()), "serviceRecordId");

        if (model.WorkOrderId.HasValue)
            form.Add(new StringContent(model.WorkOrderId.Value.ToString()), "workOrderId");

        var response = await client.PostAsync("Attachments/upload", form);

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
            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Dosya yüklenemedi. {error}";
            return View(model);
        }

        if (model.ServiceRecordId.HasValue)
            return RedirectToAction(nameof(ByServiceRecord), new { serviceRecordId = model.ServiceRecordId.Value });

        return RedirectToAction(nameof(ByWorkOrder), new { workOrderId = model.WorkOrderId!.Value });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int? serviceRecordId, int? workOrderId)
    {
        if (IsTokenMissing())
            return RedirectToAction("Login", "Auth");

        var client = CreateAuthorizedClient();

        var response = await client.DeleteAsync($"Attachments/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        if (serviceRecordId.HasValue)
            return RedirectToAction(nameof(ByServiceRecord), new { serviceRecordId = serviceRecordId.Value });

        if (workOrderId.HasValue)
            return RedirectToAction(nameof(ByWorkOrder), new { workOrderId = workOrderId.Value });

        return RedirectToAction("Index", "Dashboard");
    }
}