using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

public class ItemPedidoRepository : RepositoryBase, IItemPedidoRepository
{
    public ItemPedidoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // 1. Insere os itens de um pedido.
    public async Task InserirAsync(List<ItemPedido> itens)
    {
        if (itens.Count == 0)
            return;

        const string sql = """
            INSERT INTO tb_item_pedido (
                qt_item,
                vl_unitario,
                co_pedido,
                co_jogo
            )
            VALUES (
                @quantidade,
                @precoUnitario,
                @idPedido,
                @idJogo
            );
            """;

        await using var conexao = await AbrirConexaoAsync();

        foreach (var item in itens)
        {
            await using var comando = CriarComando(conexao, sql);

            AdicionarParametro(comando, "@quantidade", item.Quantidade);
            AdicionarParametro(comando, "@precoUnitario", item.PrecoUnitario);
            AdicionarParametro(comando, "@idPedido", item.IdPedido);
            AdicionarParametro(comando, "@idJogo", item.IdJogo);

            await ExecutarGravacaoAsync(comando);
        }
    }
    public async Task<List<ItemPedido>> ListarPorPedidosAsync(
    List<int> idsPedidos)
{
    var itens = new List<ItemPedido>();

    if (idsPedidos.Count == 0)
        return itens;

    var ids = idsPedidos.Distinct().ToList();

    var parametros = ids
        .Select((id, indice) => $"@pedido{indice}")
        .ToList();

    var sql = $"""
        SELECT co_seq_item_pedido,
               qt_item,
               vl_unitario,
               co_pedido,
               co_jogo
        FROM tb_item_pedido
        WHERE co_pedido IN ({string.Join(", ", parametros)})
        ORDER BY co_pedido, co_seq_item_pedido;
        """;

    await using var conexao = await AbrirConexaoAsync();
    await using var comando = CriarComando(conexao, sql);

    for (var indice = 0; indice < ids.Count; indice++)
    {
        AdicionarParametro(
            comando, parametros[indice], ids[indice]);
    }

    await using var leitor = await comando.ExecuteReaderAsync();

    while (await leitor.ReadAsync())
    {
        itens.Add(new ItemPedido
        {
            Id = leitor.GetInt32(
                leitor.GetOrdinal("co_seq_item_pedido")),
            Quantidade = leitor.GetInt32(
                leitor.GetOrdinal("qt_item")),
            PrecoUnitario = leitor.GetDecimal(
                leitor.GetOrdinal("vl_unitario")),
            IdPedido = leitor.GetInt32(
                leitor.GetOrdinal("co_pedido")),
            IdJogo = leitor.GetInt32(
                leitor.GetOrdinal("co_jogo"))
        });
    }

    return itens;
}
}
