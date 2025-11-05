# Accounts Receivable .NET

A .NET-based invoice management system built with ASP.NET Core MVC and Razor Pages with HTMX. This is an interview exercise designed to evaluate candidates' abilities to work with an existing codebase, identify issues, and implement new features.

## Technology Stack

- **.NET 9.0** - Latest version of .NET
- **ASP.NET Core MVC** - Web application framework
- **Razor Pages** - Server-side rendered UI
- **HTMX** - Modern web interactions without JavaScript
- **Tailwind CSS** - Utility-first CSS framework
- **Entity Framework Core** - ORM with In-Memory database
- **xUnit** - Unit testing framework
- **Moq** - Mocking framework for unit tests

## Project Structure

```
accounts-receivable-dotnet/
├── AccountsReceivable.Core/                   # Domain models and interfaces
├── AccountsReceivable.Infrastructure/         # External services & data
├── AccountsReceivable.Web/                    # Web application
├── AccountsReceivable.Web.Tests/              # Unit tests for web layer
├── AccountsReceivable.Web.IntegrationTests/   # Integration tests for the whole app
└── External.CurrencyExchange/                 # External service
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A code editor (Visual Studio 2022, VS Code, or Rider recommended)

### Running the Application

First, clone the repository:
```bash
git clone [repository-url]
cd accounts-receivable-dotnet
```

Then, start the web application:
```bash
dotnet run --project AccountsReceivable.Web
```

Open your browser and navigate to `http://localhost:5001`

### Building the Solution

To build all projects:
```bash
dotnet build
```

This is done out-of-the-box when running the app or the tests.

### Testing the Solution

To run all tests:
```bash
dotnet test
```

To run only unit tests:
```bash
dotnet test AccountsReceivable.Web.Tests
```

To run only integration tests:
```bash
dotnet test AccountsReceivable.Web.IntegrationTests
```

## Currency Service

The [CurrencyService](./External.CurrencyExchange/README.md) lives in the `External.CurrencyExchange` project. We'll treat it as if it was coming from an external Nuget package.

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
await currencyService.ConvertAsync(100, "USD", "JPY");
// 11000.0
```