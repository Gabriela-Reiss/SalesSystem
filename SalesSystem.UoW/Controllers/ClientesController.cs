using Microsoft.AspNetCore.Mvc;
using SalesSystem.UoW.Models;
using SalesSystem.UoW.Services;

namespace SalesSystem.UoW.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _service;

    public ClientesController(ClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.ObterTodos());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var cliente = _service.ObterPorId(id);
        if (cliente == null)
            return NotFound();

        return Ok(cliente);
    }

    [HttpGet("nome/{nome}")]
    public IActionResult GetByNome(string nome)
    {
        var cliente = _service.ObterPorNome(nome);
        if (cliente == null)
            return NotFound();

        return Ok(cliente);
    }

    [HttpGet("ativos")]
    public IActionResult GetClientesAtivos()
    {
        var clientes = _service.ObterClientesAtivos;
        return Ok(clientes);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Cliente cliente)
    {
        await _service.CriarClienteAsync(cliente);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPost("cliente-pedido")]
    public async Task<IActionResult> PostClientePedido(string nomeCliente, decimal valor)
    {
        await _service.CriarClienteComPedidoAsync(nomeCliente, valor);
        return Ok();
    }

    [HttpPut("{id}/desativar")]
    public async Task<IActionResult> Desativar(int id)
    {
        try
        {
            await _service.DesativarClienteAsync(id);
            return NoContent(); 
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/ativar")]
    public async Task<IActionResult> Ativar(int id)
    {
        try
        {
            await _service.AtivarClienteAsync(id);
            return NoContent(); 
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
