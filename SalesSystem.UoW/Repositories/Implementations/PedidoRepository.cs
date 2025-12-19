using Microsoft.EntityFrameworkCore;
using SalesSystem.UoW.Context;
using SalesSystem.UoW.Models;
using SalesSystem.UoW.Repositories.Interfaces;

namespace SalesSystem.UoW.Repositories.Implementations;

public class PedidoRepository : GenericRepository<Pedido>, IPedidoRepository
{
    public PedidoRepository(SalesSystemDbContext context) : base(context)
    {
    }

    public IEnumerable<Pedido> ObterPedidosPorCliente(int clienteId)
    {
        return _dbSet.Include(p => p.Cliente)
            .Where(p => p.ClienteId == clienteId)
            .ToList();
    }
}
