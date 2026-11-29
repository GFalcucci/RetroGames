using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(
        Genero genero)
    {
        return new ListarGeneroResponseApiModel
        {
            Id = genero.Id,
            Nome = genero.Nome
        };
    }

    public static Genero ParaModel(
        InserirGeneroRequestApiModel modelo)
    {
        return new Genero
        {
            Nome = modelo.Nome
        };
    }

    public static Genero ParaModel(
        AlterarGeneroRequestApiModel modelo)
    {
        return new Genero
        {
            Nome = modelo.Nome
        };
    }
}