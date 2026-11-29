using System.Net;
using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Repository.Interfaces;
using RetroGames.Services;
using RetroGames.Services.Interfaces;

namespace RetroGames.WebApi.UnitTests.Services;

public class ConsultaPedidoServiceTests
{
    private const int IdUsuarioLogado = 7;

    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IPedidoRepository> _pedidos = new();
    private readonly Mock<IItemPedidoRepository> _itens = new();
    private readonly Mock<ISituacaoPedidoRepository> _situacoes = new();
    private readonly Mock<IJogoRepository> _jogos = new();
    private readonly Mock<IUsuarioAtual> _usuario = new();

    private readonly PedidoService _servico;

    public ConsultaPedidoServiceTests()
    {
        _repositorio.Setup(r => r.Pedido).Returns(_pedidos.Object);
        _repositorio.Setup(r => r.ItemPedido).Returns(_itens.Object);
        _repositorio.Setup(r => r.SituacaoPedido).Returns(_situacoes.Object);
        _repositorio.Setup(r => r.Jogo).Returns(_jogos.Object);

        _usuario.Setup(u => u.Id).Returns(IdUsuarioLogado);
        _usuario.Setup(u => u.EhAdministrador).Returns(false);

        _servico = new PedidoService(
            _repositorio.Object, _usuario.Object);
    }

    private static Pedido CriarPedido(int id, int idUsuario)
    {
        return new Pedido
        {
            Id = id,
            IdUsuario = idUsuario,
            DataPedido = new DateTime(2026, 11, 28, 20, 0, 0),
            IdSituacaoPedido = SituacaoPedidoIds.Pendente,
            Total = 100m
        };
    }

    private void ConfigurarDetalhes(int idPedido)
    {
        _itens
            .Setup(r => r.ListarPorPedidosAsync(
                It.Is<List<int>>(ids =>
                    ids.Count == 1 && ids.Contains(idPedido))))
            .ReturnsAsync(new List<ItemPedido>
            {
                new()
                {
                    IdPedido = idPedido,
                    IdJogo = 1,
                    Quantidade = 2,
                    PrecoUnitario = 50m
                }
            });

        _situacoes
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<SituacaoPedido>
            {
                new()
                {
                    Id = SituacaoPedidoIds.Pendente,
                    Descricao = "Pendente"
                }
            });

        // O jogo ficou inativo e mudou de preço depois da compra.
        var jogos = new List<Jogo>
        {
            new()
            {
                Id = 1,
                Nome = "Super Mario World",
                Preco = 999m,
                Ativo = false
            }
        };

        _jogos
            .Setup(r => r.ListarAsync(
                null,
                null,
                It.Is<List<int>>(ids =>
                    ids.Count == 1 && ids.Contains(1)),
                true,
                1,
                1))
            .ReturnsAsync((jogos, jogos.Count));
    }

    [Fact]
    public async Task ListarMeus_SemPedidos_RetornaListaVazia()
    {
        _pedidos
            .Setup(r => r.ListarPorUsuarioAsync(IdUsuarioLogado))
            .ReturnsAsync(new List<Pedido>());

        var resultado = await _servico.ListarMeusAsync();

        Assert.Empty(resultado);

        _pedidos.Verify(
            r => r.ListarPorUsuarioAsync(IdUsuarioLogado),
            Times.Once);

        _itens.Verify(
            r => r.ListarPorPedidosAsync(It.IsAny<List<int>>()),
            Times.Never);
    }

    [Fact]
    public async Task ListarMeus_ConsultaUsuarioLogadoEPreservaPrecoPago()
    {
        _pedidos
            .Setup(r => r.ListarPorUsuarioAsync(IdUsuarioLogado))
            .ReturnsAsync(new List<Pedido>
            {
                CriarPedido(10, IdUsuarioLogado)
            });

        ConfigurarDetalhes(10);

        var resultado = await _servico.ListarMeusAsync();

        var pedido = Assert.Single(resultado);
        var item = Assert.Single(pedido.Itens);

        Assert.Equal(10, pedido.Id);
        Assert.Equal("Pendente", pedido.Situacao);
        Assert.Equal(100m, pedido.Total);
        Assert.Equal(DateTimeKind.Utc, pedido.DataPedido.Kind);
        Assert.Equal("Super Mario World", item.NomeJogo);
        Assert.Equal(2, item.Quantidade);
        Assert.Equal(50m, item.PrecoUnitario);
        Assert.Equal(100m, item.Subtotal);

        _pedidos.Verify(
            r => r.ListarPorUsuarioAsync(IdUsuarioLogado),
            Times.Once);

        _pedidos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(7, false)]
    [InlineData(99, true)]
    public async Task BuscarPorId_DonoOuAdministrador_PodeConsultar(
        int idDono, bool administrador)
    {
        _usuario.Setup(u => u.EhAdministrador).Returns(administrador);

        _pedidos
            .Setup(r => r.BuscarPorIdAsync(10))
            .ReturnsAsync(CriarPedido(10, idDono));

        ConfigurarDetalhes(10);

        var pedido = await _servico.BuscarPorIdAsync(10);

        Assert.Equal(10, pedido.Id);
        Assert.Equal("Pendente", pedido.Situacao);
        Assert.Equal(100m, pedido.Total);

        var item = Assert.Single(pedido.Itens);
        Assert.Equal(50m, item.PrecoUnitario);
        Assert.Equal(100m, item.Subtotal);
    }

    [Fact]
    public async Task BuscarPorId_OutroUsuario_Lanca403SemConsultarItens()
    {
        _pedidos
            .Setup(r => r.BuscarPorIdAsync(10))
            .ReturnsAsync(CriarPedido(10, 99));

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.BuscarPorIdAsync(10));

        Assert.Equal(113, erro.Erro.Code);
        Assert.Equal(HttpStatusCode.Forbidden, erro.Erro.Status);
        Assert.Equal(
            "Você não tem acesso a este pedido.",
            erro.Erro.Mensagem);

        _itens.VerifyNoOtherCalls();
        _situacoes.VerifyNoOtherCalls();
        _jogos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task BuscarPorId_Inexistente_Lanca404()
    {
        _pedidos
            .Setup(r => r.BuscarPorIdAsync(999999))
            .ReturnsAsync((Pedido?)null);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.BuscarPorIdAsync(999999));

        Assert.Equal(109, erro.Erro.Code);
        Assert.Equal(HttpStatusCode.NotFound, erro.Erro.Status);
        Assert.Equal("Pedido não encontrado.", erro.Erro.Mensagem);

        _itens.VerifyNoOtherCalls();
        _situacoes.VerifyNoOtherCalls();
        _jogos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Consultas_SemUsuario_NaoAcessamRepositorio()
    {
        _usuario.Setup(u => u.Id).Returns((int?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _servico.ListarMeusAsync());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _servico.BuscarPorIdAsync(10));

        _pedidos.VerifyNoOtherCalls();
        _itens.VerifyNoOtherCalls();
        _situacoes.VerifyNoOtherCalls();
        _jogos.VerifyNoOtherCalls();
    }
}