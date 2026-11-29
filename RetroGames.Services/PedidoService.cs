using System.Transactions;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services.Interfaces;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services;

public class PedidoService : IPedidoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IUsuarioAtual _usuarioAtual;

    public PedidoService(
        IRepositorySet repositorio,
        IUsuarioAtual usuarioAtual)
    {
        _repositorio = repositorio;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<Pedido> InserirAsync(List<ItemPedido> itens)
    {
        var idUsuario = _usuarioAtual.Id
            ?? throw new InvalidOperationException(
                "O pedido exige um usuário autenticado.");

        var idsJogos = itens
            .Select(item => item.IdJogo)
            .Distinct()
            .ToList();

        // Lê os jogos (inclusive inativos) para decidir os erros 110 e 111.
        var resultado = await _repositorio.Jogo.ListarAsync(
            null,
            null,
            idsJogos,
            true,
            1,
            idsJogos.Count);

        var jogos = resultado.Jogos;

        // 1. Todo jogo precisa existir e estar ativo (110).
        foreach (var item in itens)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == item.IdJogo);

            if (jogo == null || !jogo.Ativo)
            {
                throw new BusinessRuleException(
                    BusinessErrors.JogoIndisponivel);
            }
        }

        // 2. Todo jogo precisa ter estoque para a quantidade pedida (111).
        foreach (var item in itens)
        {
            var jogo = jogos.First(j => j.Id == item.IdJogo);

            if (jogo.Estoque < item.Quantidade)
            {
                throw EstoqueInsuficiente(jogo);
            }
        }

        // 3. O preço vem do banco, nunca do que o front enviou.
        foreach (var item in itens)
        {
            item.PrecoUnitario = jogos.First(j => j.Id == item.IdJogo).Preco;
        }

        var pedido = new Pedido
        {
            DataPedido = DateTime.UtcNow,
            IdUsuario = idUsuario,
            IdSituacaoPedido = SituacaoPedidoIds.Pendente,
            Total = itens.Sum(item => item.PrecoUnitario * item.Quantidade)
        };

        var opcoesTransacao = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout
        };

        using var transacao = new TransactionScope(
            TransactionScopeOption.Required,
            opcoesTransacao,
            TransactionScopeAsyncFlowOption.Enabled);

        pedido.Id = await _repositorio.Pedido.InserirAsync(pedido);

        foreach (var item in itens)
        {
            item.IdPedido = pedido.Id;
        }

        await _repositorio.ItemPedido.InserirAsync(itens);

        foreach (var item in itens)
        {
            // Se outra compra levou o estoque entre a leitura e aqui,
            // a baixa falha: a exceção impede o Complete e tudo é desfeito.
            var baixou = await _repositorio.Jogo.BaixarEstoqueAsync(
                item.IdJogo,
                item.Quantidade);

            if (!baixou)
            {
                throw EstoqueInsuficiente(
                    jogos.First(j => j.Id == item.IdJogo));
            }
        }

        transacao.Complete();

        return pedido;
    }
       public async Task<List<PedidoServiceModel>> ListarMeusAsync()
    {
        var idUsuario = _usuarioAtual.Id
            ?? throw new InvalidOperationException(
                "A consulta exige um usuário autenticado.");

        var pedidos = await _repositorio.Pedido
            .ListarPorUsuarioAsync(idUsuario);

        return await MontarDetalhesAsync(pedidos);
    }

    public async Task<PedidoServiceModel> BuscarPorIdAsync(int id)
    {
        var idUsuario = _usuarioAtual.Id
            ?? throw new InvalidOperationException(
                "A consulta exige um usuário autenticado.");

        var pedido = await _repositorio.Pedido.BuscarPorIdAsync(id);

        if (pedido is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PedidoNaoEncontrado);
        }

        if (pedido.IdUsuario != idUsuario &&
            !_usuarioAtual.EhAdministrador)
        {
            throw new BusinessRuleException(
                BusinessErrors.AcessoPedidoNegado);
        }

        var detalhes = await MontarDetalhesAsync([pedido]);

        return detalhes.Single();
    }
        public async Task<List<PedidoServiceModel>> ListarTodosAsync(int? idSituacao)
    {
        if (idSituacao.HasValue)
        {
            await ConferirSituacaoAsync(idSituacao.Value);
        }

        var pedidos = await _repositorio.Pedido.ListarAsync(idSituacao);

        return await MontarDetalhesAsync(pedidos);
    }

    public async Task<PedidoServiceModel> AlterarSituacaoAsync(
        int idPedido,
        int idSituacao)
    {
        var pedido = await _repositorio.Pedido.BuscarPorIdAsync(idPedido);

        if (pedido is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PedidoNaoEncontrado);
        }

        await ConferirSituacaoAsync(idSituacao);

        await _repositorio.Pedido.AlterarSituacaoAsync(idPedido, idSituacao);

        pedido.IdSituacaoPedido = idSituacao;

        var detalhes = await MontarDetalhesAsync([pedido]);

        return detalhes.Single();
    }

    // Confere se a situação existe (erro 112).
    private async Task ConferirSituacaoAsync(int idSituacao)
    {
        var situacoes = await _repositorio.SituacaoPedido.ListarAsync();

        if (!situacoes.Any(situacao => situacao.Id == idSituacao))
        {
            throw new BusinessRuleException(
                BusinessErrors.SituacaoNaoEncontrada);
        }
    }
    private async Task<List<PedidoServiceModel>> MontarDetalhesAsync(
        List<Pedido> pedidos)
    {
        if (pedidos.Count == 0)
            return [];

        var idsPedidos = pedidos.Select(p => p.Id).ToList();

        var itens = await _repositorio.ItemPedido
            .ListarPorPedidosAsync(idsPedidos);

        var situacoes = await _repositorio.SituacaoPedido.ListarAsync();

        var idsJogos = itens
            .Select(item => item.IdJogo)
            .Distinct()
            .ToList();

        var nomesJogos = new Dictionary<int, string>();

        if (idsJogos.Count > 0)
        {
            // Jogos inativos continuam aparecendo no histórico.
            var resultado = await _repositorio.Jogo.ListarAsync(
                null, null, idsJogos, true, 1, idsJogos.Count);

            nomesJogos = resultado.Jogos
                .ToDictionary(jogo => jogo.Id, jogo => jogo.Nome);
        }

        var descricoes = situacoes.ToDictionary(
            situacao => situacao.Id,
            situacao => situacao.Descricao);

        var itensPorPedido = itens.ToLookup(item => item.IdPedido);

        return pedidos.Select(pedido => new PedidoServiceModel
        {
            Id = pedido.Id,
            DataPedido = DateTime.SpecifyKind(
                pedido.DataPedido, DateTimeKind.Utc),
            Situacao = descricoes[pedido.IdSituacaoPedido],
            Total = pedido.Total,
            Itens = itensPorPedido[pedido.Id]
                .Select(item => new ItemPedidoServiceModel
                {
                    IdJogo = item.IdJogo,
                    NomeJogo = nomesJogos.GetValueOrDefault(
                        item.IdJogo, "Jogo indisponível"),
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario
                })
                .ToList()
        }).ToList();
    }


    private static BusinessRuleException EstoqueInsuficiente(Jogo jogo)
    {
        return new BusinessRuleException(
            BusinessErrors.EstoqueInsuficiente with
            {
                Mensagem = $"Estoque insuficiente para {jogo.Nome}."
            });
    }
}
