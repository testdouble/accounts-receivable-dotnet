# Currency Service

The `CurrencyService` lives in the `External.CurrencyExchange` project. We'll treat it as if it was coming from an external Nuget package.

It provides two public methods:

```csharp
Task<decimal?> GetExchangeRateAsync(string from, string to);
Task<decimal?> ConvertAsync(decimal amount, string from, string to);
```

We can use it like so:

```csharp
// Get the rate to convert from one currency to another. Note this expects cents not dollars
await currencyService.GetExchangeRateAsync("USD", "JPY");
// 110.0

// Convert a specific amount from cents to yen.
await currencyService.ConvertAsync(100, string from, string to);
// 11000.0
```