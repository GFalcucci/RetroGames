using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface IPedidoRepository
{
    // Insere um pedido e retorna o ID gerado pelo banco.
    Task<int> InserirAsync(Pedido pedido);

    // Lista os pedidos de um usuário.
    Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario);
    Task<Pedido?> BuscarPorIdAsync(int id);
}