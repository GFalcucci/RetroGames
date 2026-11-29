using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class SituacaoPedidoMapper
{
    public static ListarSituacaoPedidoResponseApiModel ParaResponse(
        SituacaoPedido situacao)
    {
        return new ListarSituacaoPedidoResponseApiModel
        {
            Id = situacao.Id,
            Descricao = situacao.Descricao
        };
    }
}