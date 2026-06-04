using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;

namespace ServisTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AutomationController : ControllerBase
{
    private readonly IPartRepository _partRepository;
    private readonly IConfiguration _configuration;

    public AutomationController(
        IPartRepository partRepository,
        IConfiguration configuration)
    {
        _partRepository = partRepository;
        _configuration = configuration;
    }

    [HttpGet("low-stock-parts")]
    public async Task<IActionResult> GetLowStockParts()
    {
        if (!IsValidAutomationKey())
            return Unauthorized(new { message = "Geçersiz automation api key." });

        var parts = await _partRepository.GetLowStockAsync();

        var result = parts.Select(x => new
        {
            x.Id,
            x.PartCode,
            x.Name,
            x.StockQuantity,
            x.MinimumStockLevel,
            x.UnitPrice,
            StockStatus = "Kritik",
            Message = $"{x.PartCode} - {x.Name} kritik stok seviyesinde. Mevcut stok: {x.StockQuantity}, minimum stok: {x.MinimumStockLevel}"
        }).ToList();

        return Ok(new
        {
            HasLowStock = result.Any(),
            Count = result.Count,
            CheckedAt = DateTime.Now,
            Parts = result
        });
    }

    [HttpGet("daily-summary")]
    public IActionResult GetDailySummary()
    {
        if (!IsValidAutomationKey())
            return Unauthorized(new { message = "Geçersiz automation api key." });

        return Ok(new
        {
            Message = "Daily summary endpoint hazır. Bir sonraki adımda servis, fatura ve stok özetleri buraya eklenecek.",
            CheckedAt = DateTime.Now
        });
    }

    private bool IsValidAutomationKey()
    {
        var expectedKey = _configuration["Automation:ApiKey"];
        var incomingKey = Request.Headers["x-api-key"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(expectedKey))
            return false;

        if (string.IsNullOrWhiteSpace(incomingKey))
            return false;

        return incomingKey == expectedKey;
    }
}