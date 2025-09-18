using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Core.Interfaces;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync();
    Task<Invoice?> GetByIdAsync(Guid id);
    Task<Invoice> AddAsync(Invoice invoice);
    Task<bool> ExistsAsync(Guid id);
}