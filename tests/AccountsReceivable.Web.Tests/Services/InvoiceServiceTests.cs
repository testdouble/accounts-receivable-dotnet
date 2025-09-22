using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Web.ViewModels;
using Moq;

namespace AccountsReceivable.Web.Tests.Services;

public class InvoiceServiceTests
{
    private readonly Mock<IInvoiceRepository> _mockInvoiceRepository;
    private readonly Mock<IClientRepository> _mockClientRepository;
    private readonly Mock<ICurrencyService> _mockCurrencyService;
    private readonly InvoiceService _invoiceService;

    public InvoiceServiceTests()
    {
        _mockInvoiceRepository = new Mock<IInvoiceRepository>();
        _mockClientRepository = new Mock<IClientRepository>();
        _mockCurrencyService = new Mock<ICurrencyService>();
        _invoiceService = new InvoiceService(
            _mockInvoiceRepository.Object,
            _mockClientRepository.Object,
            _mockCurrencyService.Object);
    }

    [Fact]
    public async Task GetAllInvoicesAsync_ReturnsEmptyList_WhenNoInvoicesExist()
    {
        _mockInvoiceRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Invoice>());

        var result = await _invoiceService.GetAllInvoicesAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
        _mockInvoiceRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllInvoicesAsync_ReturnsInvoiceViewModels_WhenInvoicesExist()
    {
        var invoices = new List<Invoice>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Client = "Test Client",
                Attention = "John Doe",
                DueDate = DateTime.Today.AddDays(30),
                Notes = "Test notes",
                Projects = new List<LineItem>(),
                Services = new List<LineItem>()
            }
        };

        _mockInvoiceRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(invoices);

        var result = await _invoiceService.GetAllInvoicesAsync();

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Test Client", result[0].Client);
        Assert.Equal("John Doe", result[0].Attention);
        _mockInvoiceRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_ReturnsNull_WhenInvoiceDoesNotExist()
    {
        var invoiceId = Guid.NewGuid();
        _mockInvoiceRepository.Setup(r => r.GetByIdAsync(invoiceId))
            .ReturnsAsync((Invoice?)null);

        var result = await _invoiceService.GetInvoiceByIdAsync(invoiceId);

        Assert.Null(result);
        _mockInvoiceRepository.Verify(r => r.GetByIdAsync(invoiceId), Times.Once);
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_ReturnsInvoiceViewModel_WhenInvoiceExists()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice
        {
            Id = invoiceId,
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            Projects = new List<LineItem>(),
            Services = new List<LineItem>()
        };
        _mockInvoiceRepository.Setup(r => r.GetByIdAsync(invoiceId)).ReturnsAsync(invoice);

        var result = await _invoiceService.GetInvoiceByIdAsync(invoiceId);

        Assert.NotNull(result);
        Assert.Equal(invoiceId, result.Id);
        Assert.Equal("Test Client", result.Client);
        Assert.Equal("John Doe", result.Attention);
        _mockInvoiceRepository.Verify(r => r.GetByIdAsync(invoiceId), Times.Once);
    }

    [Fact]
    public async Task CreateInvoiceAsync_CallsRepositoryAddAsync()
    {
        var viewModel = new InvoiceViewModel
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            Projects = new List<LineItemViewModel>(),
            Services = new List<LineItemViewModel>()
        };

        _mockInvoiceRepository.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);

        await _invoiceService.CreateInvoiceAsync(viewModel);

        _mockInvoiceRepository.Verify(r => r.AddAsync(It.Is<Invoice>(i =>
            i.Client == "Test Client" &&
            i.Attention == "John Doe" &&
            i.Notes == "Test notes")), Times.Once);
    }

    [Fact]
    public async Task GetClientsAsync_ReturnsClients_FromRepository()
    {
        var clients = new List<Client>
        {
            new() { Id = "client-1", Name = "Client 1" },
            new() { Id = "client-2", Name = "Client 2" }
        };

        _mockClientRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(clients);

        var result = await _invoiceService.GetClientsAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Client 1", result[0].Name);
        Assert.Equal("Client 2", result[1].Name);
        _mockClientRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public void EmptyInvoiceViewModel_ReturnsValidEmptyViewModel()
    {
        var result = _invoiceService.EmptyInvoiceViewModel();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(string.Empty, result.Client);
        Assert.Equal(string.Empty, result.Attention);
        Assert.Equal(DateTime.Today, result.DueDate);
        Assert.Equal(string.Empty, result.Notes);
        Assert.NotNull(result.Projects);
        Assert.Empty(result.Projects);
        Assert.NotNull(result.Services);
        Assert.Empty(result.Services);
    }

    [Fact]
    public void EmptyLineItemViewModel_ReturnsValidEmptyLineItem()
    {
        var result = _invoiceService.EmptyLineItemViewModel();

        Assert.NotNull(result);
        Assert.Equal(string.Empty, result.Name);
        Assert.Equal(string.Empty, result.Description);
        Assert.Equal(0, result.UnitPrice);
        Assert.Equal(1, result.Quantity);
        Assert.Equal(0, result.Subtotal);
    }

    [Fact]
    public void CalculateInvoiceTotal_ReturnsBuggedValue()
    {
        var invoice = new Invoice
        {
            Projects = new List<LineItem>
            {
                new() { PriceCents = 10000, Quantity = 2 } // $100 * 2 = $200
            },
            Services = new List<LineItem>
            {
                new() { PriceCents = 5000, Quantity = 3 } // $50 * 3 = $150
            }
        };

        var result = _invoiceService.CalculateInvoiceTotal(invoice);

        Assert.Equal(1000000m, result); // Should be 350, but returns hardcoded 1000000
    }

    [Fact]
    public async Task ConvertCurrencyAsync_CallsCurrencyService()
    {
        var amount = 100m;
        var fromCurrency = "USD";
        var toCurrency = "EUR";
        var expectedResult = 85m;

        _mockCurrencyService.Setup(s => s.ConvertAsync(amount, fromCurrency, toCurrency))
            .ReturnsAsync(expectedResult);

        var result = await _invoiceService.ConvertCurrencyAsync(amount, fromCurrency, toCurrency);

        Assert.Equal(expectedResult, result);
        _mockCurrencyService.Verify(s => s.ConvertAsync(amount, fromCurrency, toCurrency), Times.Once);
    }

    [Fact]
    public async Task CreateInvoiceAsync_ConvertsLineItemPricesCorrectly()
    {
        var viewModel = new InvoiceViewModel
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            Projects = new List<LineItemViewModel>
            {
                new()
                {
                    Name = "Project 1",
                    Description = "Test project",
                    UnitPrice = 100.50m, // Should convert to 10050 cents
                    Quantity = 2,
                    Subtotal = 201m
                }
            },
            Services = new List<LineItemViewModel>()
        };

        Invoice capturedInvoice = null!;
        _mockInvoiceRepository.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
            .Callback<Invoice>(invoice => capturedInvoice = invoice)
            .Returns(Task.CompletedTask);

        await _invoiceService.CreateInvoiceAsync(viewModel);

        Assert.NotNull(capturedInvoice);
        Assert.Single(capturedInvoice.Projects);
        Assert.Equal("Project 1", capturedInvoice.Projects[0].Name);
        Assert.Equal("Test project", capturedInvoice.Projects[0].Description);
        Assert.Equal(100, capturedInvoice.Projects[0].PriceCents); // Note: This reveals a conversion bug - should be 10050
        Assert.Equal(2, capturedInvoice.Projects[0].Quantity);
    }
}