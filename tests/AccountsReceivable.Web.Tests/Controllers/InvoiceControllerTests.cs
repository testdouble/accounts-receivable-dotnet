using AccountsReceivable.Core.Entities;
using AccountsReceivable.Web.Controllers;
using AccountsReceivable.Web.Services;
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
    public async Task Details_ReturnsViewWithCorrectContent_WhenInvoiceExists()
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
                },
                new LineItem
                {
                    Name = "Service 1",
                    Type = LineItemType.Service,
                    Description = "Test service",
                    PriceCents = 5000,
                    Quantity = 1
                }
            ]
        };

        _mockInvoiceService.Setup(s => s.GetInvoiceByIdAsync(invoiceId))
            .ReturnsAsync(invoice);

        var result = await _controller.Details(invoiceId);

        var viewResult = Assert.IsType<ViewResult>(result);
        var content = Assert.IsType<InvoiceController.DetailsPageContent>(viewResult.Model);
        Assert.Equal(invoiceId, content.Invoice.Id);
        Assert.Equal(2, content.LineItemsByType.Count);
        Assert.Single(content.LineItemsByType[LineItemType.Project]);
        Assert.Single(content.LineItemsByType[LineItemType.Service]);
        Assert.Equal(25000, content.TotalCents);
        _mockInvoiceService.Verify(s => s.GetInvoiceByIdAsync(invoiceId), Times.Once);
    }

    [Fact]
    public async Task Details_CalculatesTotalWithPriceOverride_WhenOverrideExists()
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
                    PriceOverrideCents = 8000,
                    Quantity = 2
                }
            ]
        };

        _mockInvoiceService.Setup(s => s.GetInvoiceByIdAsync(invoiceId))
            .ReturnsAsync(invoice);

        var result = await _controller.Details(invoiceId);

        var viewResult = Assert.IsType<ViewResult>(result);
        var content = Assert.IsType<InvoiceController.DetailsPageContent>(viewResult.Model);
        Assert.Equal(16000, content.TotalCents);
    }

    [Fact]
    public async Task Details_FiltersOutZeroPriceLineItems_FromLineItemsByType()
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
                    Quantity = 1
                },
                new LineItem
                {
                    Name = "Zero Price Project",
                    Type = LineItemType.Project,
                    Description = "Free project",
                    PriceCents = 0,
                    Quantity = 1
                }
            ]
        };

        _mockInvoiceService.Setup(s => s.GetInvoiceByIdAsync(invoiceId))
            .ReturnsAsync(invoice);

        var result = await _controller.Details(invoiceId);

        var viewResult = Assert.IsType<ViewResult>(result);
        var content = Assert.IsType<InvoiceController.DetailsPageContent>(viewResult.Model);
        Assert.Single(content.LineItemsByType[LineItemType.Project]);
        Assert.Equal("Project 1", content.LineItemsByType[LineItemType.Project][0].Name);
    }

    [Fact]
    public async Task New_ReturnsViewWithClients()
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
        var clientsList = Assert.IsType<List<Client>>(viewResult.Model);
        Assert.Equal(2, clientsList.Count);
        Assert.Equal("Client 1", clientsList[0].Name);
        Assert.Equal("Client 2", clientsList[1].Name);
        _mockInvoiceService.Verify(s => s.GetClientsAsync(), Times.Once);
    }

    [Fact]
    public async Task Create_CreatesInvoiceAndRedirectsToDetails()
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

        _mockInvoiceService.Setup(s => s.CreateInvoiceAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Create(invoice);

        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirectResult.ActionName);
        Assert.Equal(invoiceId, redirectResult.RouteValues!["id"]);
        _mockInvoiceService.Verify(s => s.CreateInvoiceAsync(It.Is<Invoice>(i =>
            i.Id == invoiceId &&
            i.Client == "Test Client" &&
            i.Attention == "John Doe")), Times.Once);
    }

    [Fact]
    public void AddProject_AddsProjectLineItemAndReturnsPartialView()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            LineItems = [
                new LineItem
                {
                    Name = "Existing Project",
                    Type = LineItemType.Project,
                    PriceCents = 5000,
                    Quantity = 1
                }
            ]
        };

        var result = _controller.AddProject(invoice);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewLineItems", partialViewResult.ViewName);
        var returnedInvoice = Assert.IsType<Invoice>(partialViewResult.Model);
        Assert.Equal(2, returnedInvoice.LineItems.Count);
        Assert.Equal(LineItemType.Project, returnedInvoice.LineItems[1].Type);
    }

    [Fact]
    public void AddService_AddsServiceLineItemAndReturnsPartialView()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            LineItems = [
                new LineItem
                {
                    Name = "Existing Service",
                    Type = LineItemType.Service,
                    PriceCents = 3000,
                    Quantity = 1
                }
            ]
        };

        var result = _controller.AddService(invoice);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewLineItems", partialViewResult.ViewName);
        var returnedInvoice = Assert.IsType<Invoice>(partialViewResult.Model);
        Assert.Equal(2, returnedInvoice.LineItems.Count);
        Assert.Equal(LineItemType.Service, returnedInvoice.LineItems[1].Type);
    }

    [Fact]
    public void RemoveProject_RemovesLineItemAtIndexAndReturnsPartialView()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            LineItems = [
                new LineItem
                {
                    Name = "Project 1",
                    Type = LineItemType.Project,
                    PriceCents = 5000,
                    Quantity = 1
                },
                new LineItem
                {
                    Name = "Project 2",
                    Type = LineItemType.Project,
                    PriceCents = 6000,
                    Quantity = 1
                }
            ]
        };

        var result = _controller.RemoveProject(invoice, 0);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewLineItems", partialViewResult.ViewName);
        var returnedInvoice = Assert.IsType<Invoice>(partialViewResult.Model);
        Assert.Single(returnedInvoice.LineItems);
        Assert.Equal("Project 2", returnedInvoice.LineItems[0].Name);
    }

    [Fact]
    public void RemoveService_RemovesLineItemAtIndexAndReturnsPartialView()
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            Client = "Test Client",
            Attention = "John Doe",
            DueDate = DateTime.Today,
            Notes = "notes",
            LineItems = [
                new LineItem
                {
                    Name = "Service 1",
                    Type = LineItemType.Service,
                    PriceCents = 3000,
                    Quantity = 1
                },
                new LineItem
                {
                    Name = "Service 2",
                    Type = LineItemType.Service,
                    PriceCents = 4000,
                    Quantity = 1
                }
            ]
        };

        var result = _controller.RemoveService(invoice, 1);

        var partialViewResult = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_NewLineItems", partialViewResult.ViewName);
        var returnedInvoice = Assert.IsType<Invoice>(partialViewResult.Model);
        Assert.Single(returnedInvoice.LineItems);
        Assert.Equal("Service 1", returnedInvoice.LineItems[0].Name);
    }
}