using SalesSystem.UoW.Models;
using SalesSystem.UoW.UoW;

namespace SalesSystem.UoW.Services;

public class ClienteService
{
    private readonly IUnityOfWork _uow;

    public ClienteService(IUnityOfWork uow)
    {
        _uow = uow;
    }

    public IEnumerable<Cliente> ObterTodos()
    {
        return _uow.Clientes.ObterClientesEPedidos();
    }

    public IEnumerable<Cliente> ObterClientesAtivos()
    {
        return _uow.Clientes.ObterClientesAtivos();
    }

    public Cliente ObterPorId(int id)
    {
        return _uow.Clientes.GetById(id);
    }

    public Cliente ObterPorNome(string nome)
    {
        return _uow.Clientes.ObterClientePorNome(nome);
    }

    public async Task<Cliente> CriarClienteAsync(Cliente cliente)
    {
        _uow.Clientes.Add(cliente);
        await _uow.CommitAsync();

        return cliente;
    }

    public async Task CriarClienteComPedidoAsync(string nomeCliente, decimal valor)
    {
        var cliente = new Cliente { Nome = nomeCliente };

        cliente.Pedidos.Add(new Pedido());
        cliente.Pedidos.First().DefinirValor(valor);

        _uow.Clientes.Add(cliente);
        await _uow.CommitAsync();
    }

    public async Task DesativarClienteAsync(int id)
    {
        var cliente = _uow.Clientes.GetById(id);

        if (cliente == null)
            throw new Exception("Cliente não encontrado");

        cliente.Desativar(); 
        await _uow.CommitAsync();
    }

    public async Task AtivarClienteAsync(int id)
    {
        var cliente = _uow.Clientes.GetById(id);

        if (cliente == null)
            throw new Exception("Cliente não encontrado");

        cliente.Ativar(); 
        await _uow.CommitAsync();
    }
}
