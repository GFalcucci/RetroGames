using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [Authorize(Policy = Politicas.UsuarioAutenticado)]
    [HttpPost]
    public async Task<ActionResult<ResponseApiModel<InserirPedidoResponseApiModel>>> Inserir(
        InserirPedidoRequestApiModel modelo)
    {
        var itens = PedidoMapper.ParaModel(modelo);

        var pedido = await _pedidoService.InserirAsync(itens);

        var resposta = new ResponseApiModel<InserirPedidoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = PedidoMapper.ParaResponse(pedido),
            ErrorMessage = null
        };

        return StatusCode(StatusCodes.Status201Created, resposta);
    }

    [Authorize(Policy = Politicas.UsuarioAutenticado)]
    [HttpGet("meus")]
    public async Task<ActionResult<ResponseApiModel<List<ListarPedidoResponseApiModel>>>> ListarMeus()
    {
        var pedidos = await _pedidoService.ListarMeusAsync();

        var resposta = new ResponseApiModel<List<ListarPedidoResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = pedidos
                .Select(pedido => PedidoMapper.ParaResponse(pedido))
                .ToList(),
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [Authorize(Policy = Politicas.UsuarioAutenticado)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseApiModel<ListarPedidoResponseApiModel>>> BuscarPorId(int id)
    {
        var pedido = await _pedidoService.BuscarPorIdAsync(id);

        var resposta = new ResponseApiModel<ListarPedidoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = PedidoMapper.ParaResponse(pedido),
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpGet]
    public async Task<ActionResult<ResponseApiModel<List<ListarPedidoResponseApiModel>>>> ListarTodos(
        [FromQuery] int? idSituacao)
    {
        var pedidos = await _pedidoService.ListarTodosAsync(idSituacao);

        var resposta = new ResponseApiModel<List<ListarPedidoResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = pedidos
                .Select(pedido => PedidoMapper.ParaResponse(pedido))
                .ToList(),
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPut("{id:int}/situacao")]
    public async Task<ActionResult<ResponseApiModel<ListarPedidoResponseApiModel>>> AlterarSituacao(
        int id,
        AlterarSituacaoPedidoRequestApiModel modelo)
    {
        var pedido = await _pedidoService.AlterarSituacaoAsync(id, modelo.IdSituacao);

        var resposta = new ResponseApiModel<ListarPedidoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = PedidoMapper.ParaResponse(pedido),
            ErrorMessage = null
        };

        return Ok(resposta);
    }
}