using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Web.Services;
using Moq;

namespace AccountsReceivable.Web.Tests.Services;

public class InvoiceServiceTests
{
    private readonly Mock<IInvoiceRepository> _mockInvoiceRepository;
    private readonly Mock<IClientRepository> _mockClientRepository;
    private readonly InvoiceService _invoiceService;

    public InvoiceServiceTests()
    {
        _mockInvoiceRepository = new Mock<IInvoiceRepository>();
        _mockClientRepository = new Mock<IClientRepository>();
        _invoiceService = new InvoiceService(
            _mockInvoiceRepository.Object,
            _mockClientRepository.Object);
    }

    [Fact]
    public async Task GetAllInvoicesAsync_ReturnsEmptyList_WhenNoInvoicesExist()
    {
        _mockInvoiceRepository.Setup(r => r.GetAllAsync()).ReturnsAsync([]);

        var result = await _invoiceService.GetAllInvoicesAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
        _mockInvoiceRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllInvoicesAsync_ReturnsInvoices_WhenInvoicesExist()
    {
        List<Invoice> invoices = [
            new()
            {
                Id = Guid.NewGuid(),
                Client = "Test Client",
                Attention = "John Doe",
                DueDate = DateTime.Today.AddDays(30),
                Notes = "Test notes",
                LineItems = []
            }
        ];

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
    public async Task GetInvoiceByIdAsync_ReturnsInvoice_WhenInvoiceExists()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice
        {
            Id = invoiceId,
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            LineItems = []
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
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            LineItems = []
        };

        _mockInvoiceRepository.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);

        await _invoiceService.CreateInvoiceAsync(invoice);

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
}