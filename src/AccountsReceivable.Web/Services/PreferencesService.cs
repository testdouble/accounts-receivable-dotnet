using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.Services;

public class PreferencesService
{
    private UserPreferences _preferences = new UserPreferences { Currency = "USD" };
    public event Action? OnPreferencesChanged;

    public UserPreferences GetPreferences()
    {
        return _preferences;
    }

    public void UpdateCurrency(string currency)
    {
        _preferences.Currency = currency;
        OnPreferencesChanged?.Invoke();
    }

    public string FormatCurrency(decimal amount, string currency)
    {
        return currency switch
        {
            "USD" => $"${amount:N2}",
            "EUR" => $"€{amount:N2}",
            "JPY" => $"{amount:N0}¥",
            _ => $"{amount:N2}"
        };
    }
}