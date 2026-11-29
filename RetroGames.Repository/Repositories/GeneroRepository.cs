using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

public class GeneroRepository : RepositoryBase, IGeneroRepository
{
    public GeneroRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // Lista todos os gêneros.
    public async Task<List<Genero>> ListarAsync()
    {
        const string sql = """
            SELECT
                co_seq_genero,
                no_genero
            FROM tb_genero
            ORDER BY no_genero;
            """;

        var generos = new List<Genero>();

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        await using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            generos.Add(new Genero
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1)
            });
        }

        return generos;
    }

    // Busca um gênero pelo ID.
    public async Task<Genero?> BuscarPorIdAsync(int id)
    {
        const string sql = """
            SELECT
                co_seq_genero,
                no_genero
            FROM tb_genero
            WHERE co_seq_genero = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", id);

        await using var reader = await comando.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Genero
        {
            Id = reader.GetInt32(0),
            Nome = reader.GetString(1)
        };
    }

    // Verifica se já existe um gênero com o nome informado.
    public async Task<bool> ExisteComNomeAsync(string nome, int? idIgnorado = null)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM tb_genero
                WHERE no_genero = @nome
                  AND (@idIgnorado IS NULL
                       OR co_seq_genero <> @idIgnorado)
            );
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@nome", nome);
        AdicionarParametro(comando, "@idIgnorado", idIgnorado);

        var resultado = await comando.ExecuteScalarAsync();

        return Convert.ToInt32(resultado) == 1;
    }

    // Insere um gênero e retorna o ID gerado pelo banco.
    public async Task<int> InserirAsync(Genero genero)
    {
        const string sql = """
            INSERT INTO tb_genero (no_genero)
            VALUES (@nome);
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@nome", genero.Nome);

        await ExecutarGravacaoAsync(comando);

        return Convert.ToInt32(comando.LastInsertedId);
    }

    // Altera o nome de um gênero.
    public async Task AlterarAsync(Genero genero)
    {
        const string sql = """
            UPDATE tb_genero
            SET no_genero = @nome
            WHERE co_seq_genero = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", genero.Id);
        AdicionarParametro(comando, "@nome", genero.Nome);

        await ExecutarGravacaoAsync(comando);
    }

    // Exclui um gênero pelo ID.
    public async Task ExcluirAsync(int id)
    {
        const string sql = """
            DELETE FROM tb_genero
            WHERE co_seq_genero = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", id);

        await comando.ExecuteNonQueryAsync();
    }
}