using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.Services;

public interface IInvoiceService
{
    Task<List<Invoice>> GetAllInvoicesAsync();
    Task<Invoice?> GetInvoiceByIdAsync(Guid id);
    Task CreateInvoiceAsync(Invoice invoice);
    Task<List<Client>> GetClientsAsync();
}
