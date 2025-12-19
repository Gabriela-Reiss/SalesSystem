using SalesSystem.UoW.Repositories.Interfaces;

namespace SalesSystem.UoW.UoW;

public interface IUnityOfWork : IDisposable
{
    IClienteRepository Clientes { get; }
    IPedidoRepository Pedidos { get; }

    Task CommitAsync();
}
