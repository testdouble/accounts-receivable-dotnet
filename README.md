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
├── src/
│   ├── AccountsReceivable.Core/                   # Domain models and interfaces
│   ├── AccountsReceivable.Infrastructure/         # External services & data
│   ├── External.CurrencyExchange/        # External service implementations
│   └── AccountsReceivable.Web/                    # MVC Web application
└── tests/
    └── AccountsReceivable.Web.Tests/              # Unit tests for web layer
    └── AccountsReceivable.Web.IntegrationTests/   # Integration tests for the whole app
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
cd src/AccountsReceivable.Web
./run.sh
```

Open your browser and navigate to `http://localhost:5001`

### Building the Solution

To build all projects:
```bash
dotnet build
```

This is done out-of-the-box when running the app or the tests.

### Testing the Solution

Three different test scripts are provided. Take a look at their content if you want to see the additional bits and pieces included.
- `test.sh` for running all tests
- `test.unit.sh` for running unit tests
- `test.integration.sh` for running integration tests

A quick command to run all tests would be:
```bash
dotnet test
```

## Currency Service

The [CurrencyService](./src/External.CurrencyExchange/README.md) lives in the `External.CurrencyExchange` project. We'll treat it as if it was coming from an external Nuget package.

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