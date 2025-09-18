using Microsoft.EntityFrameworkCore;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Infrastructure.Data;

namespace AccountsReceivable.Infrastructure.Repositories;

public class InvoiceRepository(AppDbContext context) : IInvoiceRepository
{

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await context.Invoices
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(Guid id)
    {
        return await context.Invoices
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Invoice> AddAsync(Invoice invoice)
    {
        context.Invoices.Add(invoice);
        await context.SaveChangesAsync();
        return invoice;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await context.Invoices.AnyAsync(i => i.Id == id);
    }
}