using System.ComponentModel.DataAnnotations;

namespace SalesSystem.UoW.Models;

public class Cliente
{
    public int Id { get; set; }

    // Nome do cliente (obrigatório)
    [Required]
    public string? Nome { get; set; }

    // Indica se o cliente está ativo no sistema
    public bool Ativo { get; private set; }

    // Relacionamento 1:N (1 Cliente possui vários Pedidos)
    public ICollection<Pedido> Pedidos { get; set;}

    public Cliente()
    {
        Ativo = true;
        Pedidos = new List<Pedido>();
    }

    public void Desativar()
    {
        Ativo = false;
    }

    public void Ativar()
    {
        Ativo = true;
    }
}
