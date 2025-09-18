# Accounts Receivable .NET

A .NET-based invoice management system built with ASP.NET Core Web API and Blazor Server. This is an interview exercise designed to evaluate candidates' abilities to work with an existing codebase, identify issues, and implement new features.

## Technology Stack

- **.NET 9.0** - Latest version of .NET
- **ASP.NET Core Web API** - RESTful API backend
- **Blazor Server** - Interactive server-side UI framework
- **Entity Framework Core** - ORM with In-Memory database
- **MudBlazor** - Material Design component library for Blazor
- **xUnit** - Unit testing framework

## Project Structure

```
accounts-receivable-dotnet/
├── src/
│   ├── AccountsReceivable.Api/           # Web API project
│   │   └── Controllers/                  # API endpoints
│   ├── AccountsReceivable.Core/          # Domain models and interfaces
│   │   ├── Entities/                     # Domain entities
│   │   └── Interfaces/                   # Service interfaces
│   ├── AccountsReceivable.Infrastructure/ # External services & data
│   │   ├── Data/                         # EF Core context and seed data
│   │   ├── Repositories/                 # Repository implementations
│   │   └── Services/                     # Currency service
│   └── AccountsReceivable.Web/           # Blazor Server frontend
│       ├── Components/                   # Blazor components
│       │   ├── Layout/                   # Layout components
│       │   └── Pages/                    # Page components
│       └── Services/                     # Frontend services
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

2. Start the API server:
```bash
cd src/AccountsReceivable.Api
dotnet run
```
The API will start on `http://localhost:5000`

3. In a new terminal, start the Blazor Web application:
```bash
cd src/AccountsReceivable.Web
dotnet run
```
The web application will start on `http://localhost:5001`

4. Open your browser and navigate to `http://localhost:5001`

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
- **Responsive Design**: Mobile-friendly interface using MudBlazor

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

## API Endpoints

### Invoices
- `GET /api/invoices` - Get all invoices
- `GET /api/invoices/{id}` - Get invoice by ID
- `POST /api/invoices` - Create new invoice

### Clients
- `GET /api/clients` - Get all available clients

### Preferences
- `GET /api/preferences` - Get user preferences
- `PUT /api/preferences` - Update user preferences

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
dotnet ef migrations add MigrationName -p src/AccountsReceivable.Infrastructure -s src/AccountsReceivable.Api

# Update database
dotnet ef database update -p src/AccountsReceivable.Infrastructure -s src/AccountsReceivable.Api

# Add a package
dotnet add package PackageName

# Run specific project
dotnet run --project src/AccountsReceivable.Api
```

## Troubleshooting

### Port Already in Use
If ports 5000 or 5001 are already in use, you can change them in the `launchSettings.json` files in each project.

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