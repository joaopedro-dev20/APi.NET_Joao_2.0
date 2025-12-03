using ControleProdutosPedidos.Models;

namespace ControleProdutosPedidos.Dtos;

public class CreatePedidoDto
{
    public string NomeCliente { get; set; } = string.Empty;
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}
