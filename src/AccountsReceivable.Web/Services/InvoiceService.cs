using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Web.ViewModels;

namespace AccountsReceivable.Web.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository, IClientRepository clientRepository, ICurrencyService currencyService)
{
    public async Task<List<InvoiceViewModel>> GetAllInvoicesAsync()
    {
        var invoices = await invoiceRepository.GetAllAsync();

        return invoices.Select(InvoiceToViewModel).ToList();
    }

    public async Task<InvoiceViewModel?> GetInvoiceByIdAsync(Guid id)
    {
        var invoice = await invoiceRepository.GetByIdAsync(id);

        if (invoice is null)
        {
            return null;
        }

        return InvoiceToViewModel(invoice);
    }

    public async Task CreateInvoiceAsync(InvoiceViewModel viewModel)
    {
        var invoice = ViewModelToInvoice(viewModel);

        await invoiceRepository.AddAsync(invoice);
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        return await clientRepository.GetAllAsync();
    }

    public InvoiceViewModel EmptyInvoiceViewModel()
    {
        return new()
        {
            Id = Guid.NewGuid(),
            Client = string.Empty,
            Attention = string.Empty,
            DueDate = DateTime.Today,
            Notes = string.Empty,
            Projects = [],
            Services = []
        };
    }

    public LineItemViewModel EmptyLineItemViewModel()
    {
        return new()
        {
            Name = string.Empty,
            Description = string.Empty,
            UnitPrice = 0,
            Quantity = 1,
            Subtotal = 0
        };
    }

    private LineItemViewModel LineItemToViewModel(LineItem lineItem)
    {
        return new()
        {
            Name = lineItem.Name,
            Description = lineItem.Description,
            UnitPrice = lineItem.PriceCents / 100m,
            Quantity = lineItem.Quantity,
            Subtotal = lineItem.Quantity * (lineItem.PriceCents / 100m)
        };
    }

    private InvoiceViewModel InvoiceToViewModel(Invoice invoice) {
        return new()
        {
            Id = invoice.Id,
            Client = invoice.Client,
            Attention = invoice.Attention,
            DueDate = invoice.DueDate,
            Notes = invoice.Notes,
            Projects = invoice.Projects.Select(LineItemToViewModel).ToList(),
            Services = invoice.Services.Select(LineItemToViewModel).ToList()
        };
    }

    private LineItem ViewModelToLineItem(LineItemViewModel viewModel)
    {
        return new LineItem
        {
            Name = viewModel.Name,
            Description = viewModel.Description,
            DiscountPercent = null,
            PriceCents = decimal.ToInt32(viewModel.UnitPrice),
            Quantity = viewModel.Quantity
        };
    }

    private Invoice ViewModelToInvoice(InvoiceViewModel viewModel)
    {
        return new()
        {
            Id = viewModel.Id,
            Client = viewModel.Client,
            Attention = viewModel.Attention,
            DueDate = viewModel.DueDate,
            Notes = viewModel.Notes,
            Projects = viewModel.Projects.Select(ViewModelToLineItem).ToList(),
            Services = viewModel.Services.Select(ViewModelToLineItem).ToList(),
            CreatedAt = DateTime.UtcNow,
            OriginalCurrency = "USD" // TODO switch to using what's in the cookies
        };
    }

    public decimal CalculateInvoiceTotal(Invoice invoice)
    {
        // DELIBERATE BUG: Hardcoded total instead of calculating
        return 1000000m;
    }

    public async Task<decimal> ConvertCurrencyAsync(decimal amount, string from, string to)
    {
        var converted = await currencyService.ConvertAsync(amount, from, to);
        return converted;
    }
}