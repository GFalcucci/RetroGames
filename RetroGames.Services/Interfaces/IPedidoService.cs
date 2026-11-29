using RetroGames.Model.Model;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Interfaces;

public interface IPedidoService
{
    Task<Pedido> InserirAsync(List<ItemPedido> itens);

    Task<List<PedidoServiceModel>> ListarMeusAsync();

    Task<PedidoServiceModel> BuscarPorIdAsync(int id);

    // Administração: lista todos os pedidos, com filtro opcional por situação.
    Task<List<PedidoServiceModel>> ListarTodosAsync(int? idSituacao);

    // Administração: altera a situação de um pedido.
    Task<PedidoServiceModel> AlterarSituacaoAsync(int idPedido, int idSituacao);
}