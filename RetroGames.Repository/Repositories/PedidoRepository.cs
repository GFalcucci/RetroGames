using MySqlConnector;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

public class PedidoRepository : RepositoryBase, IPedidoRepository
{
    public PedidoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // 1. Insere um pedido e retorna o ID gerado pelo banco.
    public async Task<int> InserirAsync(Pedido pedido)
    {
        const string sql = """
            INSERT INTO tb_pedido (
                dt_pedido,
                vl_total,
                co_usuario,
                co_situacao_pedido
            )
            VALUES (
                @dataPedido,
                @total,
                @idUsuario,
                @idSituacaoPedido
            );
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@dataPedido", pedido.DataPedido);
        AdicionarParametro(comando, "@total", pedido.Total);
        AdicionarParametro(comando, "@idUsuario", pedido.IdUsuario);
        AdicionarParametro(comando, "@idSituacaoPedido", pedido.IdSituacaoPedido);

        await ExecutarGravacaoAsync(comando);

        return (int)comando.LastInsertedId;
    }

    // 2. Lista os pedidos de um usuário.
    public async Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario)
    {
        const string sql = """
            SELECT co_seq_pedido,
                   dt_pedido,
                   vl_total,
                   co_usuario,
                   co_situacao_pedido
            FROM tb_pedido
            WHERE co_usuario = @idUsuario
            ORDER BY dt_pedido DESC, co_seq_pedido DESC;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idUsuario", idUsuario);

        await using var leitor = await comando.ExecuteReaderAsync();

        var pedidos = new List<Pedido>();

        while (await leitor.ReadAsync())
        {
            pedidos.Add(Mapear(leitor));
        }

        return pedidos;
    }

    // 3. Busca um pedido pelo ID.
    public async Task<Pedido?> BuscarPorIdAsync(int id)
    {
        const string sql = """
            SELECT co_seq_pedido,
                   dt_pedido,
                   vl_total,
                   co_usuario,
                   co_situacao_pedido
            FROM tb_pedido
            WHERE co_seq_pedido = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", id);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return Mapear(leitor);
    }

    // 4. Lista todos os pedidos, com filtro opcional por situação.
    public async Task<List<Pedido>> ListarAsync(int? idSituacao)
    {
        const string sql = """
            SELECT co_seq_pedido,
                   dt_pedido,
                   vl_total,
                   co_usuario,
                   co_situacao_pedido
            FROM tb_pedido
            WHERE (@idSituacao IS NULL
                   OR co_situacao_pedido = @idSituacao)
            ORDER BY dt_pedido DESC, co_seq_pedido DESC;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idSituacao", idSituacao);

        await using var leitor = await comando.ExecuteReaderAsync();

        var pedidos = new List<Pedido>();

        while (await leitor.ReadAsync())
        {
            pedidos.Add(Mapear(leitor));
        }

        return pedidos;
    }

    // 5. Altera a situação de um pedido.
    public async Task AlterarSituacaoAsync(int idPedido, int idSituacao)
    {
        const string sql = """
            UPDATE tb_pedido
            SET co_situacao_pedido = @idSituacao
            WHERE co_seq_pedido = @idPedido;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idPedido", idPedido);
        AdicionarParametro(comando, "@idSituacao", idSituacao);

        await comando.ExecuteNonQueryAsync();
    }

    private static Pedido Mapear(MySqlDataReader leitor)
    {
        return new Pedido
        {
            Id = leitor.GetInt32(
                leitor.GetOrdinal("co_seq_pedido")),
            DataPedido = leitor.GetDateTime(
                leitor.GetOrdinal("dt_pedido")),
            Total = leitor.GetDecimal(
                leitor.GetOrdinal("vl_total")),
            IdUsuario = leitor.GetInt32(
                leitor.GetOrdinal("co_usuario")),
            IdSituacaoPedido = leitor.GetInt32(
                leitor.GetOrdinal("co_situacao_pedido"))
        };
    }
}