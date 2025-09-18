using System.Net.Http.Json;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;

namespace AccountsReceivable.Web.Services;

public class InvoiceService
{
    private readonly HttpClient _httpClient;
    private readonly ICurrencyService _currencyService;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(HttpClient httpClient, ICurrencyService currencyService, ILogger<InvoiceService> logger)
    {
        _httpClient = httpClient;
        _currencyService = currencyService;
        _logger = logger;
    }

    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        try
        {
            var invoices = await _httpClient.GetFromJsonAsync<List<Invoice>>("invoices");
            return invoices ?? new List<Invoice>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch invoices");
            return new List<Invoice>();
        }
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Invoice>($"invoices/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch invoice {Id}", id);
            return null;
        }
    }

    public async Task<Invoice?> CreateInvoiceAsync(Invoice invoice)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("invoices", invoice);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Invoice>();
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create invoice");
            return null;
        }
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        try
        {
            var clients = await _httpClient.GetFromJsonAsync<List<Client>>("clients");
            return clients ?? new List<Client>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch clients");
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
            var converted = await _currencyService.ConvertAsync(amount, from, to);
            return converted ?? amount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to convert currency from {From} to {To}", from, to);
            return amount;
        }
    }
}