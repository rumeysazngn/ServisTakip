using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani,Teknisyen,Muhasebe")]
[Route("api/[controller]")]
[ApiController]
public class ServiceStatusesController : ControllerBase
{
    private readonly IServiceStatusRepository _serviceStatusRepository;

    public ServiceStatusesController(IServiceStatusRepository serviceStatusRepository)
    {
        _serviceStatusRepository = serviceStatusRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var statuses = await _serviceStatusRepository.GetAllAsync();
        return Ok(statuses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var status = await _serviceStatusRepository.GetByIdAsync(id);

        if (status is null)
            return NotFound();

        return Ok(status);
    }
}