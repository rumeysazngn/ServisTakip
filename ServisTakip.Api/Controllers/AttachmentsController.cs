using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;
using System.Security.Claims;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani,Teknisyen")]
[Route("api/[controller]")]
[ApiController]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IWebHostEnvironment _environment;

    private readonly string[] _allowedExtensions =
    {
        ".jpg", ".jpeg", ".png", ".webp", ".pdf"
    };

    public AttachmentsController(
        IAttachmentRepository attachmentRepository,
        IWebHostEnvironment environment)
    {
        _attachmentRepository = attachmentRepository;
        _environment = environment;
    }

    [HttpGet("by-service-record/{serviceRecordId:int}")]
    public async Task<IActionResult> GetByServiceRecordId(int serviceRecordId)
    {
        var attachments = await _attachmentRepository.GetByServiceRecordIdAsync(serviceRecordId);
        return Ok(attachments);
    }

    [HttpGet("by-work-order/{workOrderId:int}")]
    public async Task<IActionResult> GetByWorkOrderId(int workOrderId)
    {
        var attachments = await _attachmentRepository.GetByWorkOrderIdAsync(workOrderId);
        return Ok(attachments);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromForm] int? serviceRecordId,
        [FromForm] int? workOrderId)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Dosya seçilmedi.");

        if (serviceRecordId is null && workOrderId is null)
            return BadRequest("Dosya en az bir servis kaydı veya iş emri ile ilişkilendirilmelidir.");

        if (serviceRecordId is not null && workOrderId is not null)
            return BadRequest("Dosya aynı anda hem servis kaydına hem iş emrine bağlanamaz.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_allowedExtensions.Contains(extension))
            return BadRequest("Sadece jpg, jpeg, png, webp ve pdf dosyaları yüklenebilir.");

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "attachments"
        );

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var safeOriginalFileName = Path.GetFileName(file.FileName);
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var physicalPath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var stream = new FileStream(physicalPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var uploadedByUserIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(uploadedByUserIdText, out var uploadedByUserId))
            return Unauthorized("Kullanıcı bilgisi alınamadı.");

        var filePath = $"/uploads/attachments/{uniqueFileName}";

        var attachment = new Attachment
        {
            ServiceRecordId = serviceRecordId,
            WorkOrderId = workOrderId,
            FileName = uniqueFileName,
            OriginalFileName = safeOriginalFileName,
            FilePath = filePath,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedByUserId = uploadedByUserId
        };

        var id = await _attachmentRepository.CreateAsync(attachment);
        attachment.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = attachment.Id }, attachment);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(id);

        if (attachment is null)
            return NotFound();

        return Ok(attachment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(id);

        if (attachment is null)
            return NotFound("Dosya kaydı bulunamadı.");

        var physicalPath = Path.Combine(
            _environment.WebRootPath,
            attachment.FilePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
        );

        if (System.IO.File.Exists(physicalPath))
            System.IO.File.Delete(physicalPath);

        var result = await _attachmentRepository.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}