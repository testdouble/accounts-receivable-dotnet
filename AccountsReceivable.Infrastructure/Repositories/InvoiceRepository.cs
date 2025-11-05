using AccountsReceivable.Core.Entities;
using AccountsReceivable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AccountsReceivable.Infrastructure.Repositories;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync();
    Task<Invoice?> GetByIdAsync(Guid id);
    Task AddAsync(Invoice invoice);
}

public class InvoiceRepository(AppDbContext context) : IInvoiceRepository
{

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await context.Invoices.ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(Guid id)
    {
        return await context.Invoices
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task AddAsync(Invoice invoice)
    {
        context.Invoices.Add(invoice);
        await context.SaveChangesAsync();
    }
}