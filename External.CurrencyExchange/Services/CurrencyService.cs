
namespace External.CurrencyExchange.Services;

public interface ICurrencyService
{
    Task<decimal> GetExchangeRateAsync(string from, string to);
    Task<decimal> ConvertAsync(decimal amount, string from, string to);
}

public class CurrencyService : ICurrencyService
{
    private readonly Random _random = new();
    private readonly Dictionary<string, Dictionary<string, decimal>> _exchangeRates = new()
    {
        ["USD"] = new()
        {
            ["USD"] = 1.0m,
            ["EUR"] = 0.85m,
            ["JPY"] = 110.0m
        },
        ["EUR"] = new()
        {
            ["USD"] = 1.18m,
            ["EUR"] = 1.0m,
            ["JPY"] = 129.4m
        },
        ["JPY"] = new()
        {
            ["USD"] = 0.0091m,
            ["EUR"] = 0.0077m,
            ["JPY"] = 1.0m
        }
    };

    public async Task<decimal> GetExchangeRateAsync(string from, string to)
    {
        // Simulate network delay
        await Task.Delay(_random.Next(100, 500));

        // 20% failure rate
        if (_random.NextDouble() < 0.2)
        {
            return await SimulateFailureAsync();
        }

        from = from.ToUpperInvariant();
        to = to.ToUpperInvariant();

        var rate = _exchangeRates[from][to];
        return rate;
    }

    public async Task<decimal> ConvertAsync(decimal amount, string from, string to)
    {
        var rate = await GetExchangeRateAsync(from, to);
        return amount * rate;
    }

    private async Task<decimal> SimulateFailureAsync()
    {
        var failureType = _random.Next(3);

        switch (failureType)
        {
            case 0:
                // Simulate timeout
                await Task.Delay(3000);
                throw new TimeoutException("Currency service timed out");

            case 1:
                // Simulate service unavailable
                throw new HttpRequestException("Service Unavailable")
                {
                    Data = { ["StatusCode"] = 503 }
                };

            case 2:
                // Simulate internal server error
                throw new HttpRequestException("Internal Server Error")
                {
                    Data = { ["StatusCode"] = 500 }
                };

            default:
                throw new("This should never happen");
        }
    }
}