using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani,Teknisyen,Muhasebe")]
[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportRepository _reportRepository;

    public ReportsController(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    [HttpGet("dashboard-summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var stats = await _reportRepository.GetDashboardStatsAsync();
        return Ok(stats);
    }
}