using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani")]
[Route("api/[controller]")]
[ApiController]
public class DevicesController : ControllerBase
{
    private readonly IDeviceRepository _deviceRepository;

    public DevicesController(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var devices = await _deviceRepository.GetAllAsync();
        return Ok(devices);
    }

    [HttpGet("by-customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomerId(int customerId)
    {
        var devices = await _deviceRepository.GetByCustomerIdAsync(customerId);
        return Ok(devices);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);

        if (device is null)
            return NotFound();

        return Ok(device);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Device device)
    {
        var id = await _deviceRepository.CreateAsync(device);
        device.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = device.Id }, device);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Device device)
    {
        if (id != device.Id)
            return BadRequest("Route id ile device id uyuşmuyor.");

        var result = await _deviceRepository.UpdateAsync(device);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _deviceRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}