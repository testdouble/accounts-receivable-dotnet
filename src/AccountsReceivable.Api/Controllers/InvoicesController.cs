using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;

namespace AccountsReceivable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(IInvoiceRepository invoiceRepository, ILogger<InvoicesController> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Invoice>>> GetAll()
    {
        var invoices = await _invoiceRepository.GetAllAsync();
        return Ok(invoices);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetById(Guid id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }
        return Ok(invoice);
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] Invoice invoice)
    {
        if (invoice == null)
        {
            return BadRequest("Invoice data is required");
        }

        invoice.Id = Guid.NewGuid();
        invoice.CreatedAt = DateTime.UtcNow;

        var createdInvoice = await _invoiceRepository.AddAsync(invoice);

        _logger.LogInformation("Creating invoice for client {Client}", invoice.Client);

        return CreatedAtAction(nameof(GetById), new { id = createdInvoice.Id }, createdInvoice);
    }
}