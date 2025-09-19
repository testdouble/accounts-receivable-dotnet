using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Web.Services;

namespace AccountsReceivable.Web.Controllers;

public class NavigationController(InvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> InvoiceList()
    {
        var invoices = await invoiceService.GetAllInvoicesAsync();
        return PartialView("_InvoiceNavigation", invoices);
    }
}