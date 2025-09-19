using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;

namespace AccountsReceivable.Web.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository, IClientRepository clientRepository, ICurrencyService currencyService, ILogger<InvoiceService> logger)

{
    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        return await invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
    {
        return await invoiceRepository.GetByIdAsync(id);
    }

    public async Task<Invoice?> CreateInvoiceAsync(Invoice invoice)
    {
        return await invoiceRepository.AddAsync(invoice);
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        return await clientRepository.GetAllAsync();
    }

    public decimal CalculateInvoiceTotal(Invoice invoice)
    {
        // DELIBERATE BUG: Hardcoded total instead of calculating
        return 1000000m;
    }

    public async Task<decimal> ConvertCurrencyAsync(decimal amount, string from, string to)
    {
        var converted = await currencyService.ConvertAsync(amount, from, to);
        return converted ?? amount;
    }
}