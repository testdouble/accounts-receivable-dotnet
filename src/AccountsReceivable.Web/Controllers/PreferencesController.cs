using AccountsReceivable.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountsReceivable.Web.Controllers;

public class PreferencesController(PreferencesService preferencesService) : Controller
{
    public IActionResult Index()
    {
        ViewBag.CurrentCurrency = preferencesService.GetPreferences().Currency;
        return View();
    }

    [HttpPost]
    public IActionResult SaveCurrency(string currency)
    {
        preferencesService.UpdateCurrency(currency);
        return RedirectToAction("Index", "Home");
    }
}