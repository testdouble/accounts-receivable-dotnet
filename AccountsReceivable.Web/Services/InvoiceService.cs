using AccountsReceivable.Core.Entities;
using AccountsReceivable.Infrastructure.Repositories;

namespace AccountsReceivable.Web.Services;

public interface IInvoiceService
{
    Task<List<Invoice>> GetAllInvoicesAsync();
    Task<Invoice?> GetInvoiceByIdAsync(Guid id);
    Task CreateInvoiceAsync(Invoice invoice);
    Task<List<Client>> GetClientsAsync();
}

public class InvoiceService(IInvoiceRepository invoiceRepository, IClientRepository clientRepository) : IInvoiceService
{
    public Task<List<Invoice>> GetAllInvoicesAsync()
    {
        return invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
    {
        var invoice = await invoiceRepository.GetByIdAsync(id);

        if (invoice is null)
        {
            return null;
        }

        return invoice;
    }

    public Task CreateInvoiceAsync(Invoice invoice)
    {
        return invoiceRepository.AddAsync(invoice);
    }

    public Task<List<Client>> GetClientsAsync()
    {
        return clientRepository.GetAllAsync();
    }


}