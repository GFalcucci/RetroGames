using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SituacaoPedidoController : ControllerBase
{
    private readonly ISituacaoPedidoService _situacaoPedidoService;

    public SituacaoPedidoController(
        ISituacaoPedidoService situacaoPedidoService)
    {
        _situacaoPedidoService = situacaoPedidoService;
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpGet]
    public async Task<ActionResult<ResponseApiModel<List<ListarSituacaoPedidoResponseApiModel>>>> Listar()
    {
        var situacoes = await _situacaoPedidoService.ListarAsync();

        var resposta = new ResponseApiModel<List<ListarSituacaoPedidoResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = situacoes
                .Select(SituacaoPedidoMapper.ParaResponse)
                .ToList(),
            ErrorMessage = null
        };

        return Ok(resposta);
    }
}