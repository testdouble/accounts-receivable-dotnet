using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Infrastructure.Data;

public static class SeedData
{
    public static List<Client> GetClients()
    {
        return [
            new() { Id = "circleci", Name = "CircleCi" },
            new() { Id = "newrelic", Name = "New Relic" }
        ];
    }

    public static List<Invoice> GetInvoices()
    {
        return [
            new()
            {
                Id = Guid.Parse("4090510f-9db0-46e0-aeb7-1586e8bfa3fa"),
                Client = "CircleCi",
                Attention = "Bo <bo@circleci.com>",
                DueDate = DateTime.Parse("2025-01-30"),
                Notes = "Send monthly invoices.",
                CreatedAt = DateTime.Parse("2025-01-01"),
                OriginalCurrency = "USD",
                LineItems = [
                    new()
                    {
                        Name = "Anti-virus Software",
                        Type = LineItemType.Project,
                        Description = "Subscription service for virus software.	",
                        DiscountPercent = 40,
                        PriceCents = 200_00,
                        Quantity = 1
                    },
                    new()
                    {
                        Name = "AWS",
                        Type = LineItemType.Project,
                        Description = "Monthly server costs.",
                        DiscountPercent = null,
                        PriceCents = 3800_00,
                        Quantity = 1
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Refactor of addresses module.",
                        DiscountPercent = null,
                        PriceCents = 150_00,
                        Quantity = 8
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Extract micro-service.",
                        DiscountPercent = null,
                        PriceCents = 150_00,
                        Quantity = 12
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Deploy new staging environment.",
                        DiscountPercent = null,
                        PriceCents = 150_00,
                        Quantity = 9
                    }
                ],
            },
            new()
            {
                Id = Guid.Parse("db866073-22f9-4c67-83bd-cf6ae1e1849f"),
                Client = "New Relic",
                Attention = "Matan <Matan@new-relic.com>",
                DueDate = DateTime.Parse("2025-02-15"),
                Notes = "Send weekly invoices.",
                CreatedAt = DateTime.Parse("2025-01-05"),
                OriginalCurrency = "CAD",
                LineItems = [
                    new()
                    {
                        Name = "Video Software",
                        Type = LineItemType.Project,
                        Description = "Subscription service for video software.",
                        DiscountPercent = null,
                        PriceCents = 140_00,
                        Quantity = 1
                    },
                    new()
                    {
                        Name = "Heroku",
                        Type = LineItemType.Project,
                        Description = "Monthly server costs.",
                        DiscountPercent = 50,
                        PriceCents = 280_00,
                        Quantity = 1
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Refactor of node modules.",
                        DiscountPercent = null,
                        PriceCents = 150_00,
                        Quantity = 8
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Extract service layer.",
                        DiscountPercent = 20,
                        PriceCents = 150_00,
                        Quantity = 12
                    },
                    new()
                    {
                        Name = "Software Development",
                        Type = LineItemType.Service,
                        Description = "Deploy product environments.",
                        DiscountPercent = 20,
                        PriceCents = 150_00,
                        Quantity = 9
                    }
                ],
            }
        ];
    }

    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (context.Invoices.Any())
        {
            return;
        }

        var clients = GetClients();
        await context.Clients.AddRangeAsync(clients);

        var invoices = GetInvoices();
        await context.Invoices.AddRangeAsync(invoices);

        await context.SaveChangesAsync();
    }
}