using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeneroController : ControllerBase
{
    private readonly IGeneroService _generoService;

    public GeneroController(IGeneroService generoService)
    {
        _generoService = generoService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ResponseApiModel<List<ListarGeneroResponseApiModel>>>> Listar()
    {
        var generos = await _generoService.ListarAsync();

        var generosResponse = generos
            .Select(GeneroMapper.ParaResponse)
            .ToList();

        var resposta = new ResponseApiModel<List<ListarGeneroResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = generosResponse,
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseApiModel<ListarGeneroResponseApiModel>>> ListarPorId(int id)
    {
        var genero = await _generoService.BuscarPorIdAsync(id);

        var resposta = new ResponseApiModel<ListarGeneroResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = GeneroMapper.ParaResponse(genero),
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPost]
    public async Task<ActionResult<ResponseApiModel<ListarGeneroResponseApiModel>>> Inserir(
        InserirGeneroRequestApiModel modelo)
    {
        var genero = GeneroMapper.ParaModel(modelo);

        var id = await _generoService.InserirAsync(genero);

        var criado = await _generoService.BuscarPorIdAsync(id);

        var resposta = new ResponseApiModel<ListarGeneroResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = GeneroMapper.ParaResponse(criado),
            ErrorMessage = null
        };

        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Id }, resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ResponseApiModel<ListarGeneroResponseApiModel>>> Alterar(
        int id,
        AlterarGeneroRequestApiModel modelo)
    {
        var genero = GeneroMapper.ParaModel(modelo);
        genero.Id = id;

        await _generoService.AlterarAsync(genero);

        var alterado = await _generoService.BuscarPorIdAsync(id);

        var resposta = new ResponseApiModel<ListarGeneroResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = GeneroMapper.ParaResponse(alterado),
            ErrorMessage = null
        };

        return Ok(resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ResponseApiModel<object?>>> Excluir(int id)
    {
        await _generoService.ExcluirAsync(id);

        var resposta = new ResponseApiModel<object?>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = null,
            ErrorMessage = null
        };

        return Ok(resposta);
    }
}