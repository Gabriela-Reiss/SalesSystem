using Microsoft.EntityFrameworkCore;
using SalesSystem.UoW.Context;
using SalesSystem.UoW.Models;
using SalesSystem.UoW.Repositories.Interfaces;

namespace SalesSystem.UoW.Repositories.Implementations;

public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
{
    public ClienteRepository(SalesSystemDbContext context) : base(context)
    {
    }

    public Cliente ObterClientePorNome(string nome)
    {
        return _dbSet.FirstOrDefault(c => c.Nome == nome);
    }

    public IEnumerable<Cliente> ObterClientesAtivos()
    {
        return _dbSet.Where(c => c.Ativo).ToList();
    }

    public IEnumerable<Cliente> ObterClientesEPedidos()
    {
        return _dbSet.Include(c => c.Pedidos).ToList();
    }
}
