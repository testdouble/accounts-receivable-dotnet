using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Web.ViewModels;
using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.Controllers;

public class InvoiceController(IInvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> Details(Guid id)
    {
        var invoice = await invoiceService.GetInvoiceByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }

        var viewModel = InvoiceToViewModel(invoice);

        return View(viewModel);
    }

    public async Task<IActionResult> New()
    {
        var clients = await invoiceService.GetClientsAsync();
        var viewModel = new InvoiceCreationViewModel
        {
            Invoice = EmptyInvoiceViewModel(),
            Clients = clients.Select(client => new DropdownItem
            {
                Key = client.Name,
                Name = client.Name,
                Selected = false
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(InvoiceViewModel submittedViewModel)
    {
        var invoice = ViewModelToInvoice(submittedViewModel);

        await invoiceService.CreateInvoiceAsync(invoice);
        return RedirectToAction("Details", new { id = submittedViewModel.Id });
    }

    [HttpPost]
    public IActionResult AddProject(InvoiceViewModel currentForm)
    {
        var projects = currentForm.Projects;

        projects.Add(EmptyLineItemViewModel());

        return PartialView("_NewProjects", projects);
    }

    [HttpPost]
    public IActionResult AddService(InvoiceViewModel currentForm)
    {
        var services = currentForm.Services;

        services.Add(EmptyLineItemViewModel());

        return PartialView("_NewServices", services);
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
            InvoiceTotal = 0m,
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

    private InvoiceViewModel InvoiceToViewModel(Invoice invoice)
    {

        var projects = invoice
            .LineItems
            .Where(lineItem => lineItem is { Type: LineItemType.Project, PriceCents: not 0 })
            .Select(LineItemToViewModel)
            .ToList();

        var services = invoice
            .LineItems
            .Where(lineItem => lineItem is { Type: LineItemType.Service, PriceCents: not 0 })
            .Select(LineItemToViewModel)
            .ToList();

        var invoiceTotal = invoice.LineItems.Sum(lineItem =>
        {
            var priceCents = lineItem.PriceOverrideCents ?? lineItem.PriceCents;
            var totalCents = priceCents * lineItem.Quantity;
            return totalCents / 100m;
        });

        return new()
        {
            Id = invoice.Id,
            Client = invoice.Client,
            Attention = invoice.Attention,
            DueDate = invoice.DueDate,
            Notes = invoice.Notes,
            InvoiceTotal = invoiceTotal,
            Projects = projects,
            Services = services
        };
    }

    private LineItemViewModel LineItemToViewModel(LineItem lineItem)
    {
        var priceCents = lineItem.PriceOverrideCents ?? lineItem.PriceCents;
        return new()
        {
            Name = lineItem.Name,
            Description = lineItem.Description,
            UnitPrice = priceCents / 100m,
            Quantity = lineItem.Quantity,
            Subtotal = lineItem.Quantity * (priceCents / 100m)
        };
    }

    private Invoice ViewModelToInvoice(InvoiceViewModel viewModel)
    {
        var projectLineItems = viewModel.Projects.Select(project => ViewModelToLineItem(project, LineItemType.Project));
        var serviceLineItems = viewModel.Services.Select(service => ViewModelToLineItem(service, LineItemType.Service));

        return new()
        {
            Id = viewModel.Id,
            Client = viewModel.Client,
            Attention = viewModel.Attention,
            DueDate = viewModel.DueDate,
            Notes = viewModel.Notes,
            LineItems = projectLineItems.Concat(serviceLineItems).ToList(),
            CreatedAt = DateTime.UtcNow,
            OriginalCurrency = "USD"
        };
    }
    
    private LineItem ViewModelToLineItem(LineItemViewModel viewModel, LineItemType type)
    {
        return new LineItem
        {
            Name = viewModel.Name,
            Type = type,
            Description = viewModel.Description,
            DiscountPercent = null,
            PriceCents = decimal.ToInt32(viewModel.UnitPrice),
            Quantity = viewModel.Quantity
        };
    }
}