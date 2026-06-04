using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;
using ServisTakip.Api.Services;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class ServiceRecordsController : ControllerBase
{
    private readonly IServiceRecordRepository _serviceRecordRepository;
    private readonly IServiceStatusHistoryRepository _historyRepository;
    private readonly N8nNotificationService _n8nNotificationService;

    public ServiceRecordsController(
        IServiceRecordRepository serviceRecordRepository,
        IServiceStatusHistoryRepository historyRepository,
        N8nNotificationService n8nNotificationService)
    {
        _serviceRecordRepository = serviceRecordRepository;
        _historyRepository = historyRepository;
        _n8nNotificationService = n8nNotificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _serviceRecordRepository.GetAllAsync();
        return Ok(records);
    }

    [HttpGet("by-status/{statusId:int}")]
    public async Task<IActionResult> GetByStatusId(int statusId)
    {
        var records = await _serviceRecordRepository.GetByStatusIdAsync(statusId);
        return Ok(records);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _serviceRecordRepository.GetByIdAsync(id);

        if (record is null)
            return NotFound();

        return Ok(record);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ServiceRecord serviceRecord)
    {
        if (string.IsNullOrWhiteSpace(serviceRecord.ServiceNumber))
        {
            serviceRecord.ServiceNumber = GenerateServiceNumber();
        }

        if (serviceRecord.StatusId == 0)
        {
            serviceRecord.StatusId = 2; // Beklemede
        }

        var id = await _serviceRecordRepository.CreateAsync(serviceRecord);
        serviceRecord.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = serviceRecord.Id }, serviceRecord);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ServiceRecord serviceRecord)
    {
        if (id != serviceRecord.Id)
            return BadRequest("Route id ile service record id uyuşmuyor.");

        var currentRecord = await _serviceRecordRepository.GetByIdAsync(id);

        if (currentRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        var oldStatusId = currentRecord.StatusId;

        var result = await _serviceRecordRepository.UpdateAsync(serviceRecord);

        if (!result)
            return NotFound();

        if (oldStatusId != serviceRecord.StatusId)
        {
            var notification = await _serviceRecordRepository.GetStatusNotificationAsync(id);

            if (notification is not null)
            {
                await _n8nNotificationService.SendServiceStatusChangedAsync(notification);
            }
        }

        return NoContent();
    }

    [HttpPatch("{id:int}/change-status")]
    public async Task<IActionResult> ChangeStatus(int id, StatusChangeRequest request)
    {
        var currentRecord = await _serviceRecordRepository.GetByIdAsync(id);

        if (currentRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        var oldStatusId = currentRecord.StatusId;

        if (oldStatusId == request.NewStatusId)
            return NoContent();

        var updateResult = await _serviceRecordRepository.ChangeStatusAsync(id, request.NewStatusId);

        if (!updateResult)
            return NotFound();

        var history = new ServiceStatusHistory
        {
            ServiceRecordId = id,
            OldStatusId = oldStatusId,
            NewStatusId = request.NewStatusId,
            ChangedByUserId = request.ChangedByUserId,
            Note = request.Note
        };

        await _historyRepository.CreateAsync(history);

        var notification = await _serviceRecordRepository.GetStatusNotificationAsync(id);

        if (notification is not null)
        {
            await _n8nNotificationService.SendServiceStatusChangedAsync(notification);
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _serviceRecordRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }

    private static string GenerateServiceNumber()
    {
        return $"SRV-{DateTime.Now:yyyyMMddHHmmss}";
    }
}