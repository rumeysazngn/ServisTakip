using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using System.Security.Claims;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class WorkOrderPartsController : ControllerBase
{
    private readonly IWorkOrderPartRepository _workOrderPartRepository;
    private readonly IWorkOrderRepository _workOrderRepository;
    private readonly IPartRepository _partRepository;
    private readonly IStockMovementRepository _stockMovementRepository;

    public WorkOrderPartsController(
        IWorkOrderPartRepository workOrderPartRepository,
        IWorkOrderRepository workOrderRepository,
        IPartRepository partRepository,
        IStockMovementRepository stockMovementRepository)
    {
        _workOrderPartRepository = workOrderPartRepository;
        _workOrderRepository = workOrderRepository;
        _partRepository = partRepository;
        _stockMovementRepository = stockMovementRepository;
    }

    private int GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdValue, out var userId))
            return userId;

        return 1;
    }

    [HttpGet("by-work-order/{workOrderId:int}")]
    public async Task<IActionResult> GetByWorkOrderId(int workOrderId)
    {
        var parts = await _workOrderPartRepository.GetByWorkOrderIdAsync(workOrderId);
        return Ok(parts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var workOrderPart = await _workOrderPartRepository.GetByIdAsync(id);

        if (workOrderPart is null)
            return NotFound();

        return Ok(workOrderPart);
    }

    [HttpPost]
    public async Task<IActionResult> Create(WorkOrderPartCreateRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest("Parça miktarı 0'dan büyük olmalıdır.");

        var workOrder = await _workOrderRepository.GetByIdAsync(request.WorkOrderId);

        if (workOrder is null)
            return NotFound("İş emri bulunamadı.");

        var part = await _partRepository.GetByIdAsync(request.PartId);

        if (part is null)
            return NotFound("Parça bulunamadı.");

        if (part.StockQuantity < request.Quantity)
            return BadRequest("Yetersiz stok.");

        var workOrderPart = new WorkOrderPart
        {
            WorkOrderId = request.WorkOrderId,
            PartId = request.PartId,
            Quantity = request.Quantity,
            UnitPrice = part.UnitPrice
        };

        var id = await _workOrderPartRepository.CreateAsync(workOrderPart);
        workOrderPart.Id = id;

        await _partRepository.UpdateStockAsync(request.PartId, -request.Quantity);

        var stockMovement = new StockMovement
        {
            PartId = request.PartId,
            MovementType = "Exit",
            Quantity = request.Quantity,
            WorkOrderId = request.WorkOrderId,
            Description = "İş emrinde parça kullanıldı.",
            CreatedByUserId = GetCurrentUserId()
        };

        await _stockMovementRepository.CreateAsync(stockMovement);

        return CreatedAtAction(nameof(GetById), new { id = workOrderPart.Id }, workOrderPart);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var workOrderPart = await _workOrderPartRepository.GetByIdAsync(id);

        if (workOrderPart is null)
            return NotFound("İş emri parçası bulunamadı.");

        var deleteResult = await _workOrderPartRepository.DeleteAsync(id);

        if (!deleteResult)
            return NotFound();

        await _partRepository.UpdateStockAsync(workOrderPart.PartId, workOrderPart.Quantity);

        var stockMovement = new StockMovement
        {
            PartId = workOrderPart.PartId,
            MovementType = "Entry",
            Quantity = workOrderPart.Quantity,
            WorkOrderId = workOrderPart.WorkOrderId,
            Description = "İş emrinden parça silindiği için stok iadesi yapıldı.",
            CreatedByUserId = GetCurrentUserId()
        };

        await _stockMovementRepository.CreateAsync(stockMovement);

        return NoContent();
    }
}