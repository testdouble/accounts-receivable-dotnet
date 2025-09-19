using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Web.ViewModels;

namespace AccountsReceivable.Web.Controllers;

public class InvoiceController(InvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> Details(Guid id)
    {
        var invoice = await invoiceService.GetInvoiceByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }

        var viewModel = new InvoiceViewModel
        {
            Id = invoice.Id,
            Client = invoice.Client,
            Attention = invoice.Attention,
            DueDate = invoice.DueDate,
            Notes = invoice.Notes,
            Projects = invoice.Projects.Select(p => new LineItemViewModel
            {
                Name = p.Name,
                Description = p.Description,
                UnitPrice = p.PriceCents / 100m,
                Quantity = p.Quantity,
                Subtotal = p.Quantity * (p.PriceCents / 100m)
            }).ToList(),
            Services = invoice.Services.Select(s => new LineItemViewModel
            {
                Name = s.Name,
                Description = s.Description,
                UnitPrice = s.PriceCents / 100m,
                Quantity = s.Quantity,
                Subtotal = s.Quantity * (s.PriceCents / 100m)
            }).ToList()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> New()
    {
        var clients = await invoiceService.GetClientsAsync();
        var viewModel = new InvoiceCreationViewModel
        {
            Invoice = new InvoiceViewModel
        {
            Id = Guid.NewGuid(),
            Client = string.Empty,
            Attention = string.Empty,
            DueDate = DateTime.Today,
            Notes = string.Empty,
            Projects = [],
            Services = []
        },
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
    public async Task<IActionResult> Create(Invoice invoice)
    {
        if (!ModelState.IsValid)
        {
            var clients = await invoiceService.GetClientsAsync();
            var viewModel = new InvoiceCreationViewModel
            {
                Invoice =  new InvoiceViewModel
                {
                    Id = invoice.Id,
                    Client = invoice.Client,
                    Attention = invoice.Attention,
                    DueDate = invoice.DueDate,
                    Notes = invoice.Notes,
                    Projects = invoice.Projects.Select(p => new LineItemViewModel
                    {
                        Name = p.Name,
                        Description = p.Description,
                        UnitPrice = p.PriceCents / 100m,
                        Quantity = p.Quantity,
                        Subtotal = p.Quantity * (p.PriceCents / 100m)
                    }).ToList(),
                    Services = invoice.Services.Select(s => new LineItemViewModel
                    {
                        Name = s.Name,
                        Description = s.Description,
                        UnitPrice = s.PriceCents / 100m,
                        Quantity = s.Quantity,
                        Subtotal = s.Quantity * (s.PriceCents / 100m)
                    }).ToList()
                },
                Clients = clients.Select(client => new DropdownItem
                {
                    Key = client.Name,
                    Name = client.Name,
                    Selected = client.Name.Equals(invoice.Client)
                }).ToList()
            };
            return View("New", viewModel);
        }

        await invoiceService.CreateInvoiceAsync(invoice);
        return RedirectToAction("Details", new { id = invoice.Id });
    }

    [HttpPost]
    public async Task<IActionResult> AddProject(InvoiceViewModel currentForm)
    {
        var clients = await invoiceService.GetClientsAsync();

        currentForm.Projects.Add(new LineItemViewModel
        {
            Name = string.Empty,
            Description = string.Empty,
            UnitPrice = 0,
            Quantity = 1,
            Subtotal = 0
        });

        var viewModel = new InvoiceCreationViewModel
        {
            Invoice = currentForm,
            Clients = clients.Select(client => new DropdownItem
            {
                Key = client.Name,
                Name = client.Name,
                Selected = client.Name.Equals(currentForm.Client)
            }).ToList()
        };

        return PartialView("_InvoiceCreationForm", viewModel);
    }

    [HttpPost]
    public IActionResult AddService([FromBody]InvoiceViewModel currentForm)
    {
        return PartialView("_ServiceItem", new { Index = DateTime.Now.Ticks });
    }
}