using AccountsReceivable.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountsReceivable.Web.Controllers;

public class NavigationController(IInvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> InvoiceList()
    {
        var invoices = await invoiceService.GetAllInvoicesAsync();

        return PartialView("_InvoiceNavigation", invoices);
    }
}