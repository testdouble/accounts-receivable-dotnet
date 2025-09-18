using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Infrastructure.Data;

public static class SeedData
{
    public static List<Client> GetClients()
    {
        return new List<Client>
        {
            new Client { Id = "circleci", Name = "CircleCi" },
            new Client { Id = "newrelic", Name = "New Relic" }
        };
    }

    public static List<Invoice> GetInvoices()
    {
        return new List<Invoice>
        {
            new Invoice
            {
                Id = Guid.Parse("4090510f-9db0-46e0-aeb7-1586e8bfa3fa"),
                Client = "CircleCi",
                Attention = "Accounts Payable",
                DueDate = DateTime.Parse("2025-01-30"),
                Notes = "Please ensure payment is made within 30 days to avoid late fees",
                CreatedAt = DateTime.Parse("2025-01-01"),
                OriginalCurrency = "USD",
                Projects = new List<LineItem>
                {
                    new LineItem
                    {
                        Name = "Complete CI/CD Pipeline Setup",
                        Description = "Set up comprehensive CI/CD pipeline with automated testing, deployment strategies, and monitoring integration",
                        DiscountPercent = null,
                        PriceCents = 2500000,
                        Quantity = 1
                    },
                    new LineItem
                    {
                        Name = "Performance Optimization Sprint",
                        Description = "Optimize build times and reduce resource consumption across all pipelines",
                        DiscountPercent = 10,
                        PriceCents = 1800000,
                        Quantity = 2
                    }
                },
                Services = new List<LineItem>
                {
                    new LineItem
                    {
                        Name = "24/7 Pipeline Monitoring",
                        Description = "Round-the-clock monitoring of critical pipelines with instant alert system",
                        DiscountPercent = null,
                        PriceCents = 500000,
                        Quantity = 3
                    },
                    new LineItem
                    {
                        Name = "Developer Training Workshop",
                        Description = "Comprehensive training on CI/CD best practices for development team",
                        DiscountPercent = 5,
                        PriceCents = 1200000,
                        Quantity = 1
                    }
                }
            },
            new Invoice
            {
                Id = Guid.Parse("db866073-22f9-4c67-83bd-cf6ae1e1849f"),
                Client = "New Relic",
                Attention = "Engineering Department",
                DueDate = DateTime.Parse("2025-02-15"),
                Notes = "Thank you for your continued partnership. Please reference PO# NR-2025-001",
                CreatedAt = DateTime.Parse("2025-01-05"),
                OriginalCurrency = "USD",
                Projects = new List<LineItem>
                {
                    new LineItem
                    {
                        Name = "Custom Dashboard Development",
                        Description = "Build custom monitoring dashboards with real-time data visualization and alerting",
                        DiscountPercent = null,
                        PriceCents = 3500000,
                        Quantity = 1
                    },
                    new LineItem
                    {
                        Name = "APM Integration Project",
                        Description = "Integrate Application Performance Monitoring across microservices architecture",
                        DiscountPercent = 15,
                        PriceCents = 2800000,
                        Quantity = 1
                    },
                    new LineItem
                    {
                        Name = "Log Analytics Implementation",
                        Description = "Implement centralized log analytics with custom parsing and alerting rules",
                        DiscountPercent = null,
                        PriceCents = 2200000,
                        Quantity = 1
                    }
                },
                Services = new List<LineItem>
                {
                    new LineItem
                    {
                        Name = "Performance Audit",
                        Description = "Comprehensive audit of system performance with detailed recommendations",
                        DiscountPercent = null,
                        PriceCents = 800000,
                        Quantity = 2
                    },
                    new LineItem
                    {
                        Name = "On-Call Support",
                        Description = "Priority support with 15-minute response time SLA",
                        DiscountPercent = 20,
                        PriceCents = 1500000,
                        Quantity = 1
                    }
                }
            }
        };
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