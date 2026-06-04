using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani")]
[Route("api/[controller]")]
[ApiController]
public class DeviceModelsController : ControllerBase
{
    private readonly IDeviceModelRepository _deviceModelRepository;

    public DeviceModelsController(IDeviceModelRepository deviceModelRepository)
    {
        _deviceModelRepository = deviceModelRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var models = await _deviceModelRepository.GetAllAsync();
        return Ok(models);
    }

    [HttpGet("by-brand/{brandId:int}")]
    public async Task<IActionResult> GetByBrandId(int brandId)
    {
        var models = await _deviceModelRepository.GetByBrandIdAsync(brandId);
        return Ok(models);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var model = await _deviceModelRepository.GetByIdAsync(id);

        if (model is null)
            return NotFound();

        return Ok(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DeviceModel model)
    {
        var id = await _deviceModelRepository.CreateAsync(model);
        model.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DeviceModel model)
    {
        if (id != model.Id)
            return BadRequest("Route id ile model id uyuşmuyor.");

        var result = await _deviceModelRepository.UpdateAsync(model);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _deviceModelRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}