using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,Teknisyen,ServisDanismani")]
[Route("api/[controller]")]
[ApiController]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderRepository _workOrderRepository;
    private readonly IServiceRecordRepository _serviceRecordRepository;
    private readonly IServiceStatusHistoryRepository _historyRepository;

    public WorkOrdersController(
        IWorkOrderRepository workOrderRepository,
        IServiceRecordRepository serviceRecordRepository,
        IServiceStatusHistoryRepository historyRepository)
    {
        _workOrderRepository = workOrderRepository;
        _serviceRecordRepository = serviceRecordRepository;
        _historyRepository = historyRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var workOrders = await _workOrderRepository.GetAllAsync();
        return Ok(workOrders);
    }

    [HttpGet("by-technician/{technicianId:int}")]
    public async Task<IActionResult> GetByTechnicianId(int technicianId)
    {
        var workOrders = await _workOrderRepository.GetByTechnicianIdAsync(technicianId);
        return Ok(workOrders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var workOrder = await _workOrderRepository.GetByIdAsync(id);

        if (workOrder is null)
            return NotFound();

        return Ok(workOrder);
    }

    [HttpPost]
    public async Task<IActionResult> Create(WorkOrderCreateRequest request)
    {
        var serviceRecord = await _serviceRecordRepository.GetByIdAsync(request.ServiceRecordId);

        if (serviceRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        var workOrder = new WorkOrder
        {
            ServiceRecordId = request.ServiceRecordId,
            TechnicianId = request.TechnicianId,
            TechnicalNotes = request.TechnicalNotes
        };

        var id = await _workOrderRepository.CreateAsync(workOrder);
        workOrder.Id = id;

        var oldStatusId = serviceRecord.StatusId;
        var newStatusId = 3; // Teknisyene Atandı

        await _serviceRecordRepository.ChangeStatusAsync(request.ServiceRecordId, newStatusId);

        await _historyRepository.CreateAsync(new ServiceStatusHistory
        {
            ServiceRecordId = request.ServiceRecordId,
            OldStatusId = oldStatusId,
            NewStatusId = newStatusId,
            ChangedByUserId = request.TechnicianId,
            Note = "İş emri oluşturuldu ve teknisyene atandı."
        });

        return CreatedAtAction(nameof(GetById), new { id = workOrder.Id }, workOrder);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, WorkOrderUpdateRequest request)
    {
        var workOrder = await _workOrderRepository.GetByIdAsync(id);

        if (workOrder is null)
            return NotFound();

        workOrder.TechnicianId = request.TechnicianId;
        workOrder.TechnicalNotes = request.TechnicalNotes;
        workOrder.LaborCost = request.LaborCost;
        workOrder.Status = request.Status;

        var result = await _workOrderRepository.UpdateAsync(workOrder);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}/start")]
    public async Task<IActionResult> Start(int id, StatusChangeRequest request)
    {
        var workOrder = await _workOrderRepository.GetByIdAsync(id);

        if (workOrder is null)
            return NotFound("İş emri bulunamadı.");

        var serviceRecord = await _serviceRecordRepository.GetByIdAsync(workOrder.ServiceRecordId);

        if (serviceRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        var result = await _workOrderRepository.StartAsync(id);

        if (!result)
            return NotFound();

        var oldStatusId = serviceRecord.StatusId;
        var newStatusId = 4; // Devam Ediyor

        await _serviceRecordRepository.ChangeStatusAsync(workOrder.ServiceRecordId, newStatusId);

        await _historyRepository.CreateAsync(new ServiceStatusHistory
        {
            ServiceRecordId = workOrder.ServiceRecordId,
            OldStatusId = oldStatusId,
            NewStatusId = newStatusId,
            ChangedByUserId = request.ChangedByUserId,
            Note = request.Note ?? "İş emri başlatıldı."
        });

        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, WorkOrderCompleteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TechnicalNotes))
            return BadRequest("İş emrini tamamlamak için teknik not zorunludur.");

        var workOrder = await _workOrderRepository.GetByIdAsync(id);

        if (workOrder is null)
            return NotFound("İş emri bulunamadı.");

        var serviceRecord = await _serviceRecordRepository.GetByIdAsync(workOrder.ServiceRecordId);

        if (serviceRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        var result = await _workOrderRepository.CompleteAsync(
            id,
            request.TechnicalNotes,
            request.LaborCost
        );

        if (!result)
            return NotFound();

        var oldStatusId = serviceRecord.StatusId;
        var newStatusId = 6; // Tamamlandı

        await _serviceRecordRepository.ChangeStatusAsync(workOrder.ServiceRecordId, newStatusId);

        await _historyRepository.CreateAsync(new ServiceStatusHistory
        {
            ServiceRecordId = workOrder.ServiceRecordId,
            OldStatusId = oldStatusId,
            NewStatusId = newStatusId,
            ChangedByUserId = request.ChangedByUserId,
            Note = request.Note ?? "İş emri tamamlandı."
        });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _workOrderRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}