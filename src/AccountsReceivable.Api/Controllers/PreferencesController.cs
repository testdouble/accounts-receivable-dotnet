using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreferencesController : ControllerBase
{
    private const string PreferencesCookieName = "user_preferences";

    [HttpGet]
    public ActionResult<UserPreferences> Get()
    {
        var preferences = new UserPreferences();

        if (Request.Cookies.TryGetValue(PreferencesCookieName, out var currency))
        {
            preferences.Currency = currency;
        }

        return Ok(preferences);
    }

    [HttpPut]
    public ActionResult<UserPreferences> Update([FromBody] UserPreferences preferences)
    {
        if (preferences == null || string.IsNullOrWhiteSpace(preferences.Currency))
        {
            return BadRequest("Valid preferences data is required");
        }

        var allowedCurrencies = new[] { "USD", "EUR", "JPY" };
        if (!allowedCurrencies.Contains(preferences.Currency))
        {
            return BadRequest($"Currency must be one of: {string.Join(", ", allowedCurrencies)}");
        }

        Response.Cookies.Append(PreferencesCookieName, preferences.Currency, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });

        return Ok(preferences);
    }
}