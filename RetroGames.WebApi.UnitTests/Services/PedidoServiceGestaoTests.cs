using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Repository.Interfaces;
using RetroGames.Services;
using RetroGames.Services.Interfaces;

namespace RetroGames.WebApi.UnitTests.Services;

public class PedidoServiceGestaoTests
{
    private readonly Mock<IRepositorySet> _repositorioMock = new();
    private readonly Mock<IPedidoRepository> _pedidoRepositorioMock = new();
    private readonly Mock<IItemPedidoRepository> _itemPedidoRepositorioMock = new();
    private readonly Mock<ISituacaoPedidoRepository> _situacaoRepositorioMock = new();
    private readonly Mock<IUsuarioAtual> _usuarioAtualMock = new();

    private readonly PedidoService _servico;

    public PedidoServiceGestaoTests()
    {
        _repositorioMock.Setup(r => r.Pedido)
            .Returns(_pedidoRepositorioMock.Object);
        _repositorioMock.Setup(r => r.ItemPedido)
            .Returns(_itemPedidoRepositorioMock.Object);
        _repositorioMock.Setup(r => r.SituacaoPedido)
            .Returns(_situacaoRepositorioMock.Object);

        _situacaoRepositorioMock
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<SituacaoPedido>
            {
                new() { Id = SituacaoPedidoIds.Pendente, Descricao = "Pendente" },
                new() { Id = SituacaoPedidoIds.Pago, Descricao = "Pago" },
                new() { Id = SituacaoPedidoIds.Enviado, Descricao = "Enviado" },
                new() { Id = SituacaoPedidoIds.Cancelado, Descricao = "Cancelado" }
            });

        // Pedidos sem itens: a montagem do detalhe não precisa consultar jogos.
        _itemPedidoRepositorioMock
            .Setup(r => r.ListarPorPedidosAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<ItemPedido>());

        _servico = new PedidoService(
            _repositorioMock.Object,
            _usuarioAtualMock.Object);
    }

    private static Pedido CriarPedido(int id, int idSituacao)
    {
        return new Pedido
        {
            Id = id,
            DataPedido = new DateTime(2026, 11, 29, 12, 0, 0),
            Total = 100m,
            IdUsuario = 7,
            IdSituacaoPedido = idSituacao
        };
    }

    [Fact]
    public async Task ListarTodos_SemFiltro_RetornaTodosOsPedidos()
    {
        // Arrange
        _pedidoRepositorioMock
            .Setup(r => r.ListarAsync(It.Is<int?>(s => s == null)))
            .ReturnsAsync(new List<Pedido>
            {
                CriarPedido(1, SituacaoPedidoIds.Pendente),
                CriarPedido(2, SituacaoPedidoIds.Pago)
            });

        // Act
        var resultado = await _servico.ListarTodosAsync(null);

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Pendente", resultado[0].Situacao);
        Assert.Equal("Pago", resultado[1].Situacao);
    }

    [Fact]
    public async Task ListarTodos_ComFiltro_ConsultaSomenteAquelaSituacao()
    {
        // Arrange
        _pedidoRepositorioMock
            .Setup(r => r.ListarAsync(It.Is<int?>(s => s == SituacaoPedidoIds.Pago)))
            .ReturnsAsync(new List<Pedido>
            {
                CriarPedido(2, SituacaoPedidoIds.Pago)
            });

        // Act
        var resultado = await _servico.ListarTodosAsync(SituacaoPedidoIds.Pago);

        // Assert
        Assert.Single(resultado);
        Assert.Equal("Pago", resultado[0].Situacao);

        _pedidoRepositorioMock.Verify(
            r => r.ListarAsync(It.Is<int?>(s => s == SituacaoPedidoIds.Pago)),
            Times.Once);
    }

    [Fact]
    public async Task ListarTodos_SituacaoInexistente_LancaErroENaoConsultaPedidos()
    {
        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.ListarTodosAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.SituacaoNaoEncontrada.Code, excecao.Erro.Code);

        _pedidoRepositorioMock.Verify(
            r => r.ListarAsync(It.IsAny<int?>()),
            Times.Never);
    }

    [Fact]
    public async Task AlterarSituacao_PedidoInexistente_LancaErroENaoAltera()
    {
        // Arrange
        _pedidoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(999))
            .ReturnsAsync((Pedido?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.AlterarSituacaoAsync(999, SituacaoPedidoIds.Pago));

        // Assert
        Assert.Equal(BusinessErrors.PedidoNaoEncontrado.Code, excecao.Erro.Code);

        _pedidoRepositorioMock.Verify(
            r => r.AlterarSituacaoAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AlterarSituacao_SituacaoInexistente_LancaErroENaoAltera()
    {
        // Arrange
        _pedidoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(CriarPedido(1, SituacaoPedidoIds.Pendente));

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.AlterarSituacaoAsync(1, 99));

        // Assert
        Assert.Equal(BusinessErrors.SituacaoNaoEncontrada.Code, excecao.Erro.Code);

        _pedidoRepositorioMock.Verify(
            r => r.AlterarSituacaoAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AlterarSituacao_DadosValidos_GravaEDevolveNovaSituacao()
    {
        // Arrange
        _pedidoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(CriarPedido(1, SituacaoPedidoIds.Pendente));

        // Act
        var resultado = await _servico.AlterarSituacaoAsync(
            1, SituacaoPedidoIds.Enviado);

        // Assert
        Assert.Equal("Enviado", resultado.Situacao);

        _pedidoRepositorioMock.Verify(
            r => r.AlterarSituacaoAsync(1, SituacaoPedidoIds.Enviado),
            Times.Once);
    }
}