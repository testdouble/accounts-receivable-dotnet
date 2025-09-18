using Microsoft.EntityFrameworkCore;
using AccountsReceivable.Core.Entities;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Infrastructure.Data;

namespace AccountsReceivable.Infrastructure.Repositories;

public class ClientRepository(AppDbContext context) : IClientRepository
{

    public async Task<List<Client>> GetAllAsync()
    {
        return await context.Clients
            .OrderByDescending(i => i.Name)
            .ToListAsync();
    }
}