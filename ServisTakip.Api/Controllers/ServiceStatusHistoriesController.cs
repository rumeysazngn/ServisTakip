using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class ServiceStatusHistoriesController : ControllerBase
{
    private readonly IServiceStatusHistoryRepository _historyRepository;

    public ServiceStatusHistoriesController(IServiceStatusHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    [HttpGet("by-service-record/{serviceRecordId:int}")]
    public async Task<IActionResult> GetByServiceRecordId(int serviceRecordId)
    {
        var histories = await _historyRepository.GetByServiceRecordIdAsync(serviceRecordId);
        return Ok(histories);
    }
}