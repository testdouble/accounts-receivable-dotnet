using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.Services;

public class PreferencesService(IHttpContextAccessor httpContextAccessor)
{
    private UserPreferences _defaultPreferences = new() { Currency = "USD" };

    private HttpContext HttpContext => httpContextAccessor.HttpContext ?? throw new Exception("The preferences can only be accessed in an active http request");

    public UserPreferences GetPreferences()
    {
        var request = HttpContext.Request;

        if (!request.Cookies.ContainsKey("currency"))
        {
            return _defaultPreferences;
        }

        string currency = request.Cookies["currency"]!;

        return new()
        {
            Currency = currency
        };
    }

    public void UpdateCurrency(string currency)
    {
        if (!IsValidCurrency(currency))
        {
            throw new ArgumentException($"{currency} is an invalid currency", nameof(currency));
        }

        var response = HttpContext.Response;

        response.Cookies.Append("currency", currency, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = false,
            Secure = false,
            SameSite = SameSiteMode.Strict
        });
    }

    private static bool IsValidCurrency(string currency)
    {
        return currency is "USD" or "EUR" or "JPY";
    }
}