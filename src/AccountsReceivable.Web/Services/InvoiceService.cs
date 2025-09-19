using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;

namespace AccountsReceivable.Web.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository, IClientRepository clientRepository, ICurrencyService currencyService, ILogger<InvoiceService> logger)

{
    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        try
        {
            return await invoiceRepository.GetAllAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch invoices");
            return new List<Invoice>();
        }
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
    {
        try
        {
            return await invoiceRepository.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch invoice {Id}", id);
            return null;
        }
    }

    public async Task<Invoice?> CreateInvoiceAsync(Invoice invoice)
    {
        try
        {
            return await invoiceRepository.AddAsync(invoice);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create invoice");
            return null;
        }
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        try
        {
            return await clientRepository.GetAllAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch clients");
            return new List<Client>();
        }
    }

    public decimal CalculateInvoiceTotal(Invoice invoice)
    {
        // DELIBERATE BUG: Hardcoded total instead of calculating
        return 1000000m;
    }

    public async Task<decimal> ConvertCurrencyAsync(decimal amount, string from, string to)
    {
        try
        {
            var converted = await currencyService.ConvertAsync(amount, from, to);
            return converted ?? amount;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to convert currency from {From} to {To}", from, to);
            return amount;
        }
    }
}