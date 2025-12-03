using Microsoft.AspNetCore.Mvc;
using ControleProdutosPedidos.Models;
using ControleProdutosPedidos.Repositories;
using ControleProdutosPedidos.Dtos;

namespace ControleProdutosPedidos.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    // POST /orders - Criar um novo pedido
    [HttpPost]
    public ActionResult<Pedido> CriarPedido(CreatePedidoDto dto)
    {
        // Monta o objeto Pedido com base no DTO recebido
        var novoPedido = new Pedido
        {
            NomeCliente = dto.NomeCliente,
            Data = DateTime.UtcNow,
            Itens = dto.Itens.Select(i => new ItemPedido
            {
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade
            }).ToList()
        };

        // Salva no "banco" (lista em memória)
        PedidoRepository.Add(novoPedido);

        return CreatedAtAction(nameof(ObterPedidoPorId), new { id = novoPedido.Id }, novoPedido);
    }

    // GET /orders - Listar todos os pedidos
    [HttpGet]
    public ActionResult<List<Pedido>> ListarPedidos()
    {
        return Ok(PedidoRepository.GetAll());
    }

    // GET /orders/{id} - Buscar um pedido específico
    [HttpGet("{id}")]
    public ActionResult<Pedido> ObterPedidoPorId(int id)
    {
        var pedido = PedidoRepository.GetById(id);

        if (pedido == null)
            return NotFound(new { mensagem = "Pedido não encontrado." });

        return Ok(pedido);
    }
}
