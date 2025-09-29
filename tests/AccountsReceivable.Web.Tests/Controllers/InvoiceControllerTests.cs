using AccountsReceivable.Core.Entities;
using AccountsReceivable.Web.Controllers;
using AccountsReceivable.Web.Services;
using AccountsReceivable.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AccountsReceivable.Web.Tests.Controllers;

public class InvoiceControllerTests
{
    private readonly Mock<IInvoiceService> _mockInvoiceService;
    private readonly InvoiceController _controller;

    public InvoiceControllerTests()
    {
        _mockInvoiceService = new Mock<IInvoiceService>();
        _controller = new InvoiceController(_mockInvoiceService.Object);
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenInvoiceDoesNotExist()
    {
        var invoiceId = Guid.NewGuid();
        _mockInvoiceService.Setup(s => s.GetInvoiceByIdAsync(invoiceId))
            .ReturnsAsync((Invoice?)null);

        var result = await _controller.Details(invoiceId);

        Assert.IsType<NotFoundResult>(result);
        _mockInvoiceService.Verify(s => s.GetInvoiceByIdAsync(invoiceId), Times.Once);
    }

    [Fact]
    public async Task Details_ReturnsViewWithViewModel_WhenInvoiceExists()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice
        {
            Id = invoiceId,
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            LineItems = [
                new LineItem
                {
                    Name = "Project 1",
                    Type = LineItemType.Project,
                    Description = "Test project",
                    PriceCents = 10000,
                    Quantity = 2
                }
            ]
        };

        _mockInvoiceService.Setup(s => s.GetInvoiceByIdAsync(invoiceId))
            .ReturnsAsync(invoice);

        var result = await _controller.Details(invoiceId);

        var viewResult = Assert.IsType<ViewResult>(result);
        var viewModel = Assert.IsType<InvoiceViewModel>(viewResult.Model);
        Assert.Equal(invoiceId, viewModel.Id);
        Assert.Equal("Test Client", viewModel.Client);
        Assert.Equal("John Doe", viewModel.Attention);
        Assert.Single(viewModel.Projects);
        Assert.Equal(200m, viewModel.InvoiceTotal);
        _mockInvoiceService.Verify(s => s.GetInvoiceByIdAsync(invoiceId), Times.Once);
    }

    [Fact]
    public async Task New_ReturnsViewWithClientsInViewModel()
    {
        var clients = new List<Client>
        {
            new() { Id = "client-1", Name = "Client 1" },
            new() { Id = "client-2", Name = "Client 2" }
        };

        _mockInvoiceService.Setup(s => s.GetClientsAsync())
            .ReturnsAsync(clients);

        var result = await _controller.New();

        var viewResult = Assert.IsType<ViewResult>(result);
        var viewModel = Assert.IsType<InvoiceCreationViewModel>(viewResult.Model);
        Assert.NotNull(viewModel.Invoice);
        Assert.Equal(2, viewModel.Clients.Count);
        Assert.Equal("Client 1", viewModel.Clients[0].Name);
        Assert.Equal("Client 2", viewModel.Clients[1].Name);
        _mockInvoiceService.Verify(s => s.GetClientsAsync(), Times.Once);
    }

    [Fact]
    public async Task Create_CreatesInvoiceAndRedirectsToDetails()
    {
        var invoiceId = Guid.NewGuid();
        var viewModel = new InvoiceViewModel
        {
            Id = invoiceId,
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Test notes",
            Projects = [],
            Services = []
        };

        _mockInvoiceService.Setup(s => s.CreateInvoiceAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Create(viewModel);

        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirectResult.ActionName);
        Assert.Equal(invoiceId, redirectResult.RouteValues!["id"]);
        _mockInvoiceService.Verify(s => s.CreateInvoiceAsync(It.Is<Invoice>(i =>
            i.Id == invoiceId &&
            i.Client == "Test Client" &&
            i.Attention == "John Doe" &&
            i.OriginalCurrency == "USD")), Times.Once);
    }

    [Fact]
    public void AddProject_AddsEmptyProjectToList()
    {
        var viewModel = new InvoiceViewModel
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            Projects = [
                new LineItemViewModel {
                    Name = "Existing Project",
                    Quantity = 1,
                    UnitPrice = 50,
                    Description = "Description",
                    Subtotal = 50,
                }
            ],
            Services = [],
        };

        var result = _controller.AddProject(viewModel);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewProjects", partialViewResult.ViewName);
        var projects = Assert.IsType<List<LineItemViewModel>>(partialViewResult.Model);
        Assert.Equal(2, projects.Count);
        Assert.Equal("Existing Project", projects[0].Name);
        Assert.Empty(projects[1].Name);
    }

    [Fact]
    public void AddService_AddsEmptyServiceToList()
    {
        var viewModel = new InvoiceViewModel
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            Projects = [],
            Services = [
                new LineItemViewModel {
                    Name = "Existing Service",
                    Quantity = 1,
                    UnitPrice = 50,
                    Description = "Description",
                    Subtotal = 50,
                }
            ]
        };

        var result = _controller.AddService(viewModel);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewServices", partialViewResult.ViewName);
        var services = Assert.IsType<List<LineItemViewModel>>(partialViewResult.Model);
        Assert.Equal(2, services.Count);
        Assert.Equal("Existing Service", services[0].Name);
        Assert.Empty(services[1].Name);
    }

    [Fact]
    public void EmptyInvoiceViewModel_CreatesValidEmptyViewModel()
    {
        var result = _controller.EmptyInvoiceViewModel();

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Empty(result.Client);
        Assert.Empty(result.Attention);
        Assert.Equal(DateTime.Today, result.DueDate);
        Assert.Empty(result.Notes);
        Assert.Equal(0m, result.InvoiceTotal);
        Assert.Empty(result.Projects);
        Assert.Empty(result.Services);
    }

    [Fact]
    public void EmptyLineItemViewModel_CreatesValidEmptyLineItem()
    {
        var result = _controller.EmptyLineItemViewModel();

        Assert.Empty(result.Name);
        Assert.Empty(result.Description);
        Assert.Equal(0, result.UnitPrice);
        Assert.Equal(1, result.Quantity);
        Assert.Equal(0, result.Subtotal);
    }
}