using System.ComponentModel.DataAnnotations;

namespace SalesSystem.UoW.Models;

public class Pedido
{
    public int Id { get; set; }

    // Data em que o pedido foi criado
    public DateTime DataPedido { get; private set; }

    // Valor total do pedido
    [Range(0.01, double.MaxValue)]
    public decimal ValorTotal { get; private set; }

    // Chave estrangeira
    public int ClienteId { get; set; }

    // Propriedade de navegação
    public Cliente? Cliente { get; set; }

    public Pedido()
    {
        DataPedido = DateTime.Now;
    }

    public void DefinirValor(decimal valor)
    {
        if (valor <= 0) throw new ArgumentException("O valor do pedido deve ser maior que zero");

        ValorTotal = valor;
    }
}
