using ServisTakip.Domain.Dtos;
using ServisTakip.Domain.Entities;

namespace ServisTakip.Application.Interfaces;

public interface IInvoiceRepository
{
    Task<IEnumerable<InvoiceListDto>> GetAllAsync();
    Task<IEnumerable<InvoiceListDto>> GetByPaymentStatusAsync(string paymentStatus);
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice?> GetByServiceRecordIdAsync(int serviceRecordId);
    Task<int> CreateAsync(Invoice invoice);
    Task<bool> MarkAsPaidAsync(int id);
    Task<bool> DeleteAsync(int id);

    Task<decimal> GetLaborAmountByServiceRecordIdAsync(int serviceRecordId);
    Task<decimal> GetPartAmountByServiceRecordIdAsync(int serviceRecordId);
}