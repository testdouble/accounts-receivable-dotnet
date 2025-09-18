using Microsoft.EntityFrameworkCore;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Infrastructure.Data;

namespace AccountsReceivable.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly AppDbContext _context;

    public InvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(Guid id)
    {
        return await _context.Invoices
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Invoice> AddAsync(Invoice invoice)
    {
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return invoice;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Invoices.AnyAsync(i => i.Id == id);
    }
}