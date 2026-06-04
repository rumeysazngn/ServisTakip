using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IAttachmentRepository
{
    Task<IEnumerable<AttachmentListDto>> GetByServiceRecordIdAsync(int serviceRecordId);
    Task<IEnumerable<AttachmentListDto>> GetByWorkOrderIdAsync(int workOrderId);
    Task<Attachment?> GetByIdAsync(int id);
    Task<int> CreateAsync(Attachment attachment);
    Task<bool> DeleteAsync(int id);
}