using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface IGeneroRepository
{
    // Lista todos os gêneros.
    Task<List<Genero>> ListarAsync();

    // Busca um gênero pelo ID.
    Task<Genero?> BuscarPorIdAsync(int id);

    // Verifica se já existe um gênero com o nome informado.
    // O ID opcional permite ignorar o próprio gênero durante uma alteração.
    Task<bool> ExisteComNomeAsync(string nome, int? idIgnorado = null);

    // Insere um gênero e retorna o ID gerado pelo banco.
    Task<int> InserirAsync(Genero genero);

    // Altera o nome de um gênero.
    Task AlterarAsync(Genero genero);

    // Exclui um gênero pelo ID.
    Task ExcluirAsync(int id);
}