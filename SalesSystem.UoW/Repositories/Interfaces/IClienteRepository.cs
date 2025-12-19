using SalesSystem.UoW.Models;

namespace SalesSystem.UoW.Repositories.Interfaces;

public interface IClienteRepository : IGenericRepository<Cliente>
{
    IEnumerable<Cliente> ObterClientesEPedidos();
    IEnumerable<Cliente> ObterClientesAtivos();
    Cliente ObterClientePorNome(string nome);
}

