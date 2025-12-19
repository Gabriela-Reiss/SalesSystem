using SalesSystem.UoW.Context;
using SalesSystem.UoW.Repositories.Implementations;
using SalesSystem.UoW.Repositories.Interfaces;

namespace SalesSystem.UoW.UoW;

public class UnityOfWork : IUnityOfWork
{

    private readonly SalesSystemDbContext _context;

    public IClienteRepository _clientes;
    public IPedidoRepository _pedidos;

    public UnityOfWork(SalesSystemDbContext context)
    {
        _context = context;
    }

    public IClienteRepository Clientes
    {
        get
        {
            return _clientes ??= new ClienteRepository(_context);
        }
    }

    public IPedidoRepository Pedidos
    {
        get
        {
            return _pedidos ??= new PedidoRepository(_context);
        }
    }

    

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
