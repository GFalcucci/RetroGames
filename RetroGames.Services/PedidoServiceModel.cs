namespace RetroGames.Services.ServiceModels;

public class PedidoServiceModel
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public string Situacao { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<ItemPedidoServiceModel> Itens { get; set; } = [];
}