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
│   ├── AccountsReceivable.ExternalService/        # External service implementations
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

## Features

### Current Features
- **Invoice Management**: View, create, and manage invoices
- **Client Management**: Select from predefined clients (CircleCi, New Relic)
- **Line Items**: Add projects and services with quantities and pricing
- **Currency Selection**: Switch between USD, EUR, and JPY
- **Responsive Design**: Mobile-friendly interface using Tailwind CSS

### Known Issues
The application has several intentional issues that candidates are expected to identify and fix:

1. **Invoice totals are hardcoded** to $1,000,000 instead of being calculated
2. **Currency conversion is not implemented** despite having a currency selector
3. **Discount percentages are not applied** to line item calculations
4. **Currency service is unreliable** (20% failure rate) but errors are not handled gracefully
5. **No caching** of exchange rates, causing unnecessary API calls
6. **Missing validations** on the new invoice form

## Interview Exercise

### Your Task: Implement Invoice Currency Conversion

Currently, all invoice amounts are displayed in USD regardless of the user's selected currency preference. Your task is to implement proper currency conversion throughout the application.

### Requirements

1. **Calculate Invoice Totals Dynamically**
   - Fix the hardcoded $1,000,000 total
   - Calculate totals from line items: `(price × quantity) × (1 - discount%)`
   - Sum all projects and services for the invoice total

2. **Implement Currency Conversion**
   - Use the user's selected currency preference
   - Convert all amounts using the `ICurrencyService`
   - Display converted amounts throughout the application

3. **Handle Service Failures Gracefully**
   - The currency service fails 20% of the time
   - Implement proper error handling
   - Show appropriate fallback behavior (e.g., display in USD with a warning)
   - Consider implementing retry logic or caching

4. **Format Currencies Correctly**
   - USD: `$1,234.56` (prefix, 2 decimals)
   - EUR: `€1,234.56` (prefix, 2 decimals)
   - JPY: `¥123,456` (suffix, no decimals)

5. **Performance Optimization**
   - Implement caching for exchange rates
   - Avoid redundant currency API calls
   - Consider batch conversion strategies

### Evaluation Criteria

We will evaluate your solution based on:

- **Correctness**: Does the solution work as expected?
- **Code Quality**: Is the code clean, readable, and maintainable?
- **Error Handling**: How well does the solution handle failures?
- **Performance**: Are there unnecessary API calls or calculations?
- **Testing**: Did you add appropriate unit tests?
- **Architecture**: Does the solution follow SOLID principles and .NET best practices?

### Additional Challenges (Optional)

If you complete the main task, consider these additional improvements:

1. Add more comprehensive unit tests for the calculation logic (basic service tests are already included)
2. Implement a notification system for currency service failures
3. Add real-time updates when currency preferences change
4. Implement invoice editing functionality
5. Add pagination for large invoice lists

## Currency Service

The `ICurrencyService` interface provides two methods:
```csharp
Task<decimal?> GetExchangeRateAsync(string from, string to);
Task<decimal?> ConvertAsync(decimal amount, string from, string to);
```

**Note**: This service simulates an unreliable third-party API with a 20% failure rate. It can throw:
- `TimeoutException` - Service timeout
- `HttpRequestException` - HTTP 500 or 503 errors
