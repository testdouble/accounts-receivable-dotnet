using AccountsReceivable.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountsReceivable.Web.Controllers;

public class HomeController(IInvoiceService invoiceService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var invoices = await invoiceService.GetAllInvoicesAsync();
        return View(invoices);
    }
}