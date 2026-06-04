using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class PartsController : ControllerBase
{
    private readonly IPartRepository _partRepository;

    public PartsController(IPartRepository partRepository)
    {
        _partRepository = partRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parts = await _partRepository.GetAllAsync();
        return Ok(parts);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var parts = await _partRepository.GetLowStockAsync();
        return Ok(parts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var part = await _partRepository.GetByIdAsync(id);

        if (part is null)
            return NotFound();

        return Ok(part);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Part part)
    {
        var id = await _partRepository.CreateAsync(part);
        part.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = part.Id }, part);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Part part)
    {
        if (id != part.Id)
            return BadRequest("Route id ile part id uyuşmuyor.");

        var result = await _partRepository.UpdateAsync(part);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _partRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}