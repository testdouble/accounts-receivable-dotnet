using AccountsReceivable.Core.Entities;
using AccountsReceivable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AccountsReceivable.Infrastructure.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
}

public class ClientRepository(AppDbContext context) : IClientRepository
{

    public async Task<List<Client>> GetAllAsync()
    {
        return await context.Clients
            .OrderByDescending(i => i.Name)
            .ToListAsync();
    }
}