using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Web.ViewModels;

namespace AccountsReceivable.Web.Controllers;

public class NavigationController(InvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> InvoiceList()
    {
        var invoices = await invoiceService.GetAllInvoicesAsync();

        var viewModels = invoices.Select(invoice => new InvoiceNavigationViewModel
        {
            Name = invoice.Client,
            Url = Url.Action("Details", "Invoice", new { id = invoice.Id }) ?? throw new Exception("Unable to route to the invoice details page")
        }).ToList();
    


        return PartialView("_InvoiceNavigation", viewModels);
    }
}