using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Web.ViewModels;

namespace AccountsReceivable.Web.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository, IClientRepository clientRepository)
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