using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,Muhasebe")]
[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IServiceRecordRepository _serviceRecordRepository;
    private readonly IServiceStatusHistoryRepository _historyRepository;

    public InvoicesController(
        IInvoiceRepository invoiceRepository,
        IServiceRecordRepository serviceRecordRepository,
        IServiceStatusHistoryRepository historyRepository)
    {
        _invoiceRepository = invoiceRepository;
        _serviceRecordRepository = serviceRecordRepository;
        _historyRepository = historyRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var invoices = await _invoiceRepository.GetAllAsync();
        return Ok(invoices);
    }

    [HttpGet("by-payment-status/{paymentStatus}")]
    public async Task<IActionResult> GetByPaymentStatus(string paymentStatus)
    {
        var invoices = await _invoiceRepository.GetByPaymentStatusAsync(paymentStatus);
        return Ok(invoices);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);

        if (invoice is null)
            return NotFound();

        return Ok(invoice);
    }

    [HttpGet("by-service-record/{serviceRecordId:int}")]
    public async Task<IActionResult> GetByServiceRecordId(int serviceRecordId)
    {
        var invoice = await _invoiceRepository.GetByServiceRecordIdAsync(serviceRecordId);

        if (invoice is null)
            return NotFound();

        return Ok(invoice);
    }

    [HttpPost("create-from-service")]
    public async Task<IActionResult> CreateFromService(InvoiceCreateRequest request)
    {
        var serviceRecord = await _serviceRecordRepository.GetByIdAsync(request.ServiceRecordId);

        if (serviceRecord is null)
            return NotFound("Servis kaydı bulunamadı.");

        if (serviceRecord.StatusId != 6)
            return BadRequest("Sadece tamamlanmış servis kayıtları için fatura oluşturulabilir.");

        var existingInvoice = await _invoiceRepository.GetByServiceRecordIdAsync(request.ServiceRecordId);

        if (existingInvoice is not null)
            return BadRequest("Bu servis kaydı için zaten fatura oluşturulmuş.");

        var laborAmount = await _invoiceRepository.GetLaborAmountByServiceRecordIdAsync(request.ServiceRecordId);
        var partAmount = await _invoiceRepository.GetPartAmountByServiceRecordIdAsync(request.ServiceRecordId);

        var subTotal = laborAmount + partAmount;
        var vatAmount = subTotal * request.VatRate / 100;
        var totalAmount = subTotal + vatAmount;

        var invoice = new Invoice
        {
            ServiceRecordId = request.ServiceRecordId,
            InvoiceNumber = GenerateInvoiceNumber(),
            LaborAmount = laborAmount,
            PartAmount = partAmount,
            VatRate = request.VatRate,
            VatAmount = vatAmount,
            TotalAmount = totalAmount,
            PaymentStatus = "Bekliyor"
        };

        var id = await _invoiceRepository.CreateAsync(invoice);
        invoice.Id = id;

        var oldStatusId = serviceRecord.StatusId;
        var newStatusId = 7; // Faturalandı

        await _serviceRecordRepository.ChangeStatusAsync(request.ServiceRecordId, newStatusId);

        await _historyRepository.CreateAsync(new ServiceStatusHistory
        {
            ServiceRecordId = request.ServiceRecordId,
            OldStatusId = oldStatusId,
            NewStatusId = newStatusId,
            ChangedByUserId = serviceRecord.CreatedByUserId,
            Note = "Servis kaydı için fatura oluşturuldu."
        });

        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPatch("{id:int}/mark-as-paid")]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);

        if (invoice is null)
            return NotFound("Fatura bulunamadı.");

        var result = await _invoiceRepository.MarkAsPaidAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _invoiceRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }

    private static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.Now:yyyyMMddHHmmss}";
    }
}