using SalesSystem.UoW.Models;

namespace SalesSystem.UoW.Repositories.Interfaces;

public interface IPedidoRepository : IGenericRepository<Pedido>
{
    IEnumerable<Pedido> ObterPedidosPorCliente(int clienteId);
}
