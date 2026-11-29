using RetroGames.Model.Model;

namespace RetroGames.Services.Interfaces;

public interface IGeneroService
{
    Task<List<Genero>> ListarAsync();

    Task<Genero> BuscarPorIdAsync(int id);

    Task<int> InserirAsync(Genero genero);

    Task AlterarAsync(Genero genero);

    Task ExcluirAsync(int id);
}