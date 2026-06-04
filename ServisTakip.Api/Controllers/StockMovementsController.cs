using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class StockMovementsController : ControllerBase
{
    private readonly IStockMovementRepository _stockMovementRepository;
    private readonly IPartRepository _partRepository;

    public StockMovementsController(
        IStockMovementRepository stockMovementRepository,
        IPartRepository partRepository)
    {
        _stockMovementRepository = stockMovementRepository;
        _partRepository = partRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movements = await _stockMovementRepository.GetAllAsync();
        return Ok(movements);
    }

    [HttpGet("by-part/{partId:int}")]
    public async Task<IActionResult> GetByPartId(int partId)
    {
        var movements = await _stockMovementRepository.GetByPartIdAsync(partId);
        return Ok(movements);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movement = await _stockMovementRepository.GetByIdAsync(id);

        if (movement is null)
            return NotFound();

        return Ok(movement);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StockMovementCreateRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest("Miktar 0'dan büyük olmalıdır.");

        if (request.MovementType != "Entry" && request.MovementType != "Exit")
            return BadRequest("MovementType sadece 'Entry' veya 'Exit' olabilir.");

        var part = await _partRepository.GetByIdAsync(request.PartId);

        if (part is null)
            return NotFound("Parça bulunamadı.");

        if (request.MovementType == "Exit" && part.StockQuantity < request.Quantity)
            return BadRequest("Yetersiz stok.");

        var stockMovement = new StockMovement
        {
            PartId = request.PartId,
            MovementType = request.MovementType,
            Quantity = request.Quantity,
            WorkOrderId = request.WorkOrderId,
            Description = request.Description,
            CreatedByUserId = request.CreatedByUserId
        };

        var id = await _stockMovementRepository.CreateAsync(stockMovement);
        stockMovement.Id = id;

        var quantityChange = request.MovementType == "Entry"
            ? request.Quantity
            : -request.Quantity;

        await _partRepository.UpdateStockAsync(request.PartId, quantityChange);

        return CreatedAtAction(nameof(GetById), new { id = stockMovement.Id }, stockMovement);
    }
}