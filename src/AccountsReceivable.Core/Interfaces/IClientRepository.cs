using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Core.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
}