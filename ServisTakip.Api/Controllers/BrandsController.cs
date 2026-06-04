using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani")]
[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandRepository _brandRepository;

    public BrandsController(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var brands = await _brandRepository.GetAllAsync();
        return Ok(brands);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand is null)
            return NotFound();

        return Ok(brand);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Brand brand)
    {
        var id = await _brandRepository.CreateAsync(brand);
        brand.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Brand brand)
    {
        if (id != brand.Id)
            return BadRequest("Route id ile brand id uyuşmuyor.");

        var result = await _brandRepository.UpdateAsync(brand);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _brandRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}