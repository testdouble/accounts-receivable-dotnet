using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.Controllers;

public class InvoiceController(IInvoiceService invoiceService) : Controller
{
    public record DetailsPageContent(
        Invoice Invoice,
        Dictionary<LineItemType, List<LineItem>> LineItemsByType,
        int TotalCents
    );

    public async Task<IActionResult> Details(Guid id)
    {
        var invoice = await invoiceService.GetInvoiceByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }

        var lineItemsByType = invoice.LineItems
            .Where(lineItem => lineItem.PriceCents != 0m)
            .GroupBy(lineItem => lineItem.Type)
            .ToDictionary(group => group.Key, group => group.ToList());

        var totalCents = invoice.LineItems.Sum(lineItem =>
        {
            var priceCents = lineItem.PriceOverrideCents ?? lineItem.PriceCents;
            return priceCents * lineItem.Quantity;
        });

        var content = new DetailsPageContent(invoice, lineItemsByType, totalCents);

        return View(content);
    }

    public async Task<IActionResult> New()
    {
        var clients = await invoiceService.GetClientsAsync();
        return View(clients);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        await invoiceService.CreateInvoiceAsync(invoice);
        return RedirectToAction("Details", new { id = invoice.Id });
    }

    [HttpPost]
    public IActionResult AddProject(Invoice invoice)
    {
        invoice.LineItems.Add(new LineItem() { Type = LineItemType.Project });

        return PartialView("_NewLineItems", invoice);
    }

    [HttpPost]
    public IActionResult AddService(Invoice invoice)
    {
        invoice.LineItems.Add(new LineItem() { Type = LineItemType.Service });

        return PartialView("_NewLineItems", invoice);
    }

    [HttpPost]
    public IActionResult RemoveProject(Invoice invoice, int index)
    {
        invoice.LineItems.RemoveAt(index);

        return PartialView("_NewLineItems", invoice);
    }

    [HttpPost]
    public IActionResult RemoveService(Invoice invoice, int index)
    {
        invoice.LineItems.RemoveAt(index);

        return PartialView("_NewLineItems", invoice);
    }
}