namespace RetroGames.WebApi.ApiModels;

public class ListarPedidoResponseApiModel
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public string Situacao { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<ListarItemPedidoResponseApiModel> Itens { get; set; } = [];
}