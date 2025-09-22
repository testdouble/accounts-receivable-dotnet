using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;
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

        return View(invoice);
    }

    public async Task<IActionResult> New()
    {
        var clients = await invoiceService.GetClientsAsync();
        var viewModel = new InvoiceCreationViewModel
        {
            Invoice = invoiceService.EmptyInvoiceViewModel(),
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
    public async Task<IActionResult> Create(InvoiceViewModel submittedInvoice)
    {
        await invoiceService.CreateInvoiceAsync(submittedInvoice);
        return RedirectToAction("Details", new { id = submittedInvoice.Id });
    }

    [HttpPost]
    public IActionResult AddProject(InvoiceViewModel currentForm)
    {
        var projects = currentForm.Projects;

        projects.Add(invoiceService.EmptyLineItemViewModel());

        return PartialView("_NewProjects", projects);
    }

    [HttpPost]
    public IActionResult AddService(InvoiceViewModel currentForm)
    {
        var services = currentForm.Services;

        services.Add(invoiceService.EmptyLineItemViewModel());

        return PartialView("_NewServices", services);
    }
}