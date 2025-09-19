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
        return View(invoice);
    }

    public async Task<IActionResult> New()
    {
        var clients = await invoiceService.GetClientsAsync();
        var viewModel = new NewInvoiceViewModel
        {
            Invoice = new Invoice(),
            Clients = clients
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await invoiceService.CreateInvoiceAsync(invoice);
                return RedirectToAction("Details", new { id = invoice.Id });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error creating invoice");
            }
        }

        var clients = await invoiceService.GetClientsAsync();
        var viewModel = new NewInvoiceViewModel
        {
            Invoice = invoice,
            Clients = clients
        };
        return View("New", viewModel);
    }

    [HttpPost]
    public IActionResult AddProject()
    {
        return PartialView("_ProjectItem", new { Index = DateTime.Now.Ticks });
    }

    [HttpPost]
    public IActionResult AddService()
    {
        return PartialView("_ServiceItem", new { Index = DateTime.Now.Ticks });
    }
}