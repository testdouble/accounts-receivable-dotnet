namespace AccountsReceivable.Core.Interfaces;

public interface ICurrencyService
{
    Task<decimal?> GetExchangeRateAsync(string from, string to);
    Task<decimal?> ConvertAsync(decimal amount, string from, string to);
}