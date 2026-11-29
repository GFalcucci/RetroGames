using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface IPedidoRepository
{
    // Insere um pedido e retorna o ID gerado pelo banco.
    Task<int> InserirAsync(Pedido pedido);

    // Lista os pedidos de um usuário.
    Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario);

    // Busca um pedido pelo ID.
    Task<Pedido?> BuscarPorIdAsync(int id);

    // Lista todos os pedidos, com filtro opcional por situação.
    Task<List<Pedido>> ListarAsync(int? idSituacao);

    // Altera a situação de um pedido.
    Task AlterarSituacaoAsync(int idPedido, int idSituacao);
}