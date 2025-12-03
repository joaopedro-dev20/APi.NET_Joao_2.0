using ControleProdutosPedidos.Models;

namespace ControleProdutosPedidos.Repositories;

// Repositório que guarda todos os pedidos em memória
public static class PedidoRepository
{
    // Lista que funciona como um banco de dados temporário, por isso o STATIC
    private static List<Pedido> pedidos = new();

    // Variável usada para gerar IDs automáticos para cada pedido
    private static int proximoId = 1;

    // Retorna todos os pedidos cadastrados
    public static List<Pedido> GetAll() => pedidos;

    // Busca um pedido pelo ID e retorna ele, ou null se não existir
    public static Pedido? GetById(int id) =>
        pedidos.FirstOrDefault(p => p.Id == id);

    // Adiciona um novo pedido à lista
    public static Pedido Add(Pedido pedido)
    {
        pedido.Id = proximoId++; // Define um ID único automaticamente
        pedidos.Add(pedido);     // Salva o pedido na lista
        return pedido;           // Retorna o pedido criado
    }
}
