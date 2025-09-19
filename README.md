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

## Project Structure

```
accounts-receivable-dotnet/
├── src/
│   ├── AccountsReceivable.Core/          # Domain models and interfaces
│   │   ├── Entities/                     # Domain entities
│   │   └── Interfaces/                   # Service interfaces
│   ├── AccountsReceivable.Infrastructure/ # External services & data
│   │   ├── Data/                         # EF Core context and seed data
│   │   ├── Repositories/                 # Repository implementations
│   │   └── Services/                     # Currency service
│   └── AccountsReceivable.Web/           # MVC Web application
│       ├── Controllers/                  # MVC controllers
│       ├── Views/                        # Razor views
│       ├── ViewModels/                   # View models
│       └── Services/                     # Application services
└── tests/                                 # Test projects (to be added)
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A code editor (Visual Studio 2022, VS Code, or Rider recommended)

### Running the Application

1. Clone the repository:
```bash
git clone [repository-url]
cd accounts-receivable-dotnet
```

2. Start the web application:
```bash
cd src/AccountsReceivable.Web
dotnet run
```
The web application will start on `http://localhost:5001`

3. Open your browser and navigate to `http://localhost:5001`

### Building the Solution

To build all projects:
```bash
dotnet build
```

To run all tests (when implemented):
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

1. Add comprehensive unit tests for the calculation logic
2. Implement a notification system for currency service failures
3. Add real-time updates when currency preferences change
4. Implement invoice editing functionality
5. Add pagination for large invoice lists
6. Create integration tests for the API endpoints

## Application Routes

### Home
- `GET /` - Invoice dashboard with listing

### Invoices
- `GET /Invoice/Details/{id}` - View invoice details
- `GET /Invoice/New` - Create new invoice form
- `POST /Invoice/Create` - Create new invoice
- `POST /Invoice/AddProject` - Add product line item (HTMX)
- `POST /Invoice/AddService` - Add service line item (HTMX)

## Currency Service

The `ICurrencyService` interface provides two methods:
```csharp
Task<decimal?> GetExchangeRateAsync(string from, string to);
Task<decimal?> ConvertAsync(decimal amount, string from, string to);
```

**Note**: This service simulates an unreliable third-party API with a 20% failure rate. It can throw:
- `TimeoutException` - Service timeout
- `HttpRequestException` - HTTP 500 or 503 errors

## Development Notes

### Database
The application uses Entity Framework Core with an In-Memory database for simplicity. Data is seeded on startup with two sample invoices.

### Architecture Patterns
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Service registration and lifecycle management
- **Clean Architecture**: Separation of concerns between layers

### Common Commands

```bash
# Add a new migration (if switching to SQL database)
dotnet ef migrations add MigrationName -p src/AccountsReceivable.Infrastructure -s src/AccountsReceivable.Web

# Update database
dotnet ef database update -p src/AccountsReceivable.Infrastructure -s src/AccountsReceivable.Web

# Add a package
dotnet add package PackageName

# Run the web application
dotnet run --project src/AccountsReceivable.Web
```

## Troubleshooting

### Port Already in Use
If port 5001 is already in use, you can change it in the `launchSettings.json` file in the Web project.

### Currency Service Failures
The currency service is designed to fail intermittently. This is intentional and part of the exercise.

### Database Reset
Since we're using an in-memory database, restarting the application will reset all data to the initial seed data.

## Time Expectation

This exercise is designed to be completed in **2-3 hours**. Focus on:
1. Understanding the existing codebase (30 minutes)
2. Implementing the core requirements (1.5-2 hours)
3. Testing and documentation (30 minutes)

Good luck!