using AccountsReceivable.Core.Entities;
using AccountsReceivable.Infrastructure.Data;
using AccountsReceivable.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AccountsReceivable.Infrastructure.Tests.Repositories;

public class InvoiceRepositoryTests
{
    private readonly AppDbContext _context;
    private readonly InvoiceRepository _repository;

    public InvoiceRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new InvoiceRepository(_context);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoInvoicesExist()
    {
        var result = await _repository.GetAllAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsInvoices_WhenInvoicesExist()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "Test Contact",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            LineItems = []
        };
        await _context.Invoices.AddAsync(invoice);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Test Client", result[0].Client);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenInvoiceDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsInvoice_WhenInvoiceExists()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice
        {
            Id = invoiceId,
            Client = "Test Client",
            Attention = "Test Contact",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            LineItems = []
        };
        await _context.Invoices.AddAsync(invoice);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(invoiceId);

        Assert.NotNull(result);
        Assert.Equal(invoiceId, result.Id);
        Assert.Equal("Test Client", result.Client);
    }

    [Fact]
    public async Task AddAsync_AddsInvoiceToDatabase()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "New Client",
            Attention = "New Contact",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "New invoice",
            LineItems = []
        };

        await _repository.AddAsync(invoice);

        var savedInvoice = await _context.Invoices.FindAsync(invoice.Id);
        Assert.NotNull(savedInvoice);
        Assert.Equal("New Client", savedInvoice.Client);
    }
}
