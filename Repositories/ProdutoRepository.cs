using ControleProdutosPedidos.Models;

namespace ControleProdutosPedidos.Repositories;

// Repositório responsável por armazenar e gerenciar os produtos em memória
public static class ProdutoRepository
{
    // Lista estática que irá armazenar os produtos
    // Usamos static para manter o mesmo estado em toda a aplicação enquanto ela roda.
    private static List<Produto> produtos = new();
    private static int proximoId = 1; // Controle de IDs automáticos

    // Retorna todos os produtos cadastrados
    public static List<Produto> GetAll() => produtos;

    // Busca um produto pelo ID (retorna null se não encontrar)
    public static Produto? GetById(int id) =>
        produtos.FirstOrDefault(p => p.Id == id);

    // Adiciona um novo produto ao sistema e define um ID único para ele
    public static Produto Add(Produto produto)
    {
        produto.Id = proximoId++;
        produtos.Add(produto);
        return produto;
    }

    // Atualiza um produto existente
    public static void Update(Produto produto)
    {
        var existing = GetById(produto.Id);
        if (existing != null)
        {
            existing.Nome = produto.Nome;
            existing.Preco = produto.Preco;
            existing.Estoque = produto.Estoque;
        }
    }

    // Remove um produto da lista
    public static void Delete(int id)
    {
        var produto = GetById(id);
        if (produto != null)
        {
            produtos.Remove(produto);
        }
    }

    // ⚠️ Método solicitado pelo TESTE TÉCNICO:
    // Reduz o estoque de um produto ao registrar um pedido
    public static void ReduzirEstoque(int produtoId, int quantidade)
    {
        var produto = GetById(produtoId);

        if (produto != null)
        {
            produto.Estoque -= quantidade;
        }
    }
}
