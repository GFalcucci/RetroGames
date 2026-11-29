using RetroGames.Model.Model;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Interfaces;

public interface IPedidoService
{
    Task<Pedido> InserirAsync(List<ItemPedido> itens);

    Task<List<PedidoServiceModel>> ListarMeusAsync();

    Task<PedidoServiceModel> BuscarPorIdAsync(int id);
}