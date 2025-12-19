using SalesSystem.UoW.Models;
using SalesSystem.UoW.UoW;

namespace SalesSystem.UoW.Services;

public class PedidoService
{
    private readonly IUnityOfWork _uow;

    public PedidoService(IUnityOfWork uow)
    {
        _uow = uow;
    }

    public Pedido ObterPedidoPorId(int id)
    {
        return _uow.Pedidos.GetById(id);
    }

    public IEnumerable<Pedido> ObterPedidoPorCliente(int id)
    {
        return _uow.Pedidos.ObterPedidosPorCliente(id);
    }
}
