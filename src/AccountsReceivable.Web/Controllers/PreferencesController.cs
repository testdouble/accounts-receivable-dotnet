using Microsoft.AspNetCore.Mvc;

namespace AccountsReceivable.Web.Controllers;

public class PreferencesController : Controller
{
    public IActionResult Index()
    {
        var currentCurrency = Request.Cookies["currency"] ?? "USD";
        ViewBag.CurrentCurrency = currentCurrency;
        return View();
    }

    [HttpPost]
    public IActionResult SaveCurrency(string currency)
    {
        if (string.IsNullOrEmpty(currency) || !IsValidCurrency(currency))
        {
            ModelState.AddModelError("", "Invalid currency selected");
            ViewBag.CurrentCurrency = Request.Cookies["currency"] ?? "USD";
            return View("Index");
        }

        Response.Cookies.Append("currency", currency, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = false,
            Secure = false,
            SameSite = SameSiteMode.Lax
        });

        return RedirectToAction("Index", "Home");
    }

    private static bool IsValidCurrency(string currency)
    {
        return currency is "USD" or "EUR" or "JPY";
    }
}