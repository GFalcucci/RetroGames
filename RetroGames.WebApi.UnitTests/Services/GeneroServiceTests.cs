using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Repository.Interfaces;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests;

public class GeneroServiceTests
{
    private readonly Mock<IRepositorySet> _repositorioMock = new();
    private readonly Mock<IGeneroRepository> _generoRepositorioMock = new();
    private readonly Mock<IJogoGeneroRepository> _jogoGeneroRepositorioMock = new();

    private readonly GeneroService _servico;

    public GeneroServiceTests()
    {
        _repositorioMock
            .SetupGet(r => r.Genero)
            .Returns(_generoRepositorioMock.Object);

        _repositorioMock
            .SetupGet(r => r.JogoGenero)
            .Returns(_jogoGeneroRepositorioMock.Object);

        _servico = new GeneroService(_repositorioMock.Object);
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarGenerosDoRepositorio()
    {
        // Arrange
        var generosEsperados = new List<Genero>
        {
            new() { Id = 1, Nome = "Ação" },
            new() { Id = 2, Nome = "Aventura" },
            new() { Id = 3, Nome = "Esporte" }
        };

        _generoRepositorioMock
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(generosEsperados);

        // Act
        var resultado = await _servico.ListarAsync();

        // Assert
        Assert.Equal(generosEsperados, resultado);

        _generoRepositorioMock.Verify(
            r => r.ListarAsync(),
            Times.Once);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrado()
    {
        // Arrange
        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(999))
            .ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.BuscarPorIdAsync(999));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNaoEncontrado.Code, excecao.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeDuplicado_LancaErroENaoInsere()
    {
        // Arrange
        var genero = new Genero { Nome = "RPG" };

        _generoRepositorioMock
            .Setup(r => r.ExisteComNomeAsync("RPG", null))
            .ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(genero));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNomeDuplicado.Code, excecao.Erro.Code);

        _generoRepositorioMock.Verify(
            r => r.InserirAsync(It.IsAny<Genero>()),
            Times.Never);
    }

    [Fact]
    public async Task Inserir_RepositoryLancaRegistroDuplicado_ConverteParaErroDeNegocio()
    {
        // Arrange
        var genero = new Genero { Nome = "RPG" };

        _generoRepositorioMock
            .Setup(r => r.ExisteComNomeAsync("RPG", null))
            .ReturnsAsync(false);

        _generoRepositorioMock
            .Setup(r => r.InserirAsync(genero))
            .ThrowsAsync(new RegistroDuplicadoException("Registro duplicado"));

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(genero));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNomeDuplicado.Code, excecao.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeDisponivel_RemoveEspacosERetornaIdGerado()
    {
        // Arrange
        var genero = new Genero { Nome = "  Puzzle  " };

        _generoRepositorioMock
            .Setup(r => r.ExisteComNomeAsync("Puzzle", null))
            .ReturnsAsync(false);

        _generoRepositorioMock
            .Setup(r => r.InserirAsync(genero))
            .ReturnsAsync(42);

        // Act
        var id = await _servico.InserirAsync(genero);

        // Assert
        Assert.Equal(42, id);
        Assert.Equal("Puzzle", genero.Nome);
    }

    [Fact]
    public async Task Alterar_GeneroInexistente_LancaNaoEncontradoENaoAltera()
    {
        // Arrange
        var genero = new Genero { Id = 999, Nome = "RPG" };

        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(999))
            .ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.AlterarAsync(genero));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNaoEncontrado.Code, excecao.Erro.Code);

        _generoRepositorioMock.Verify(
            r => r.AlterarAsync(It.IsAny<Genero>()),
            Times.Never);
    }

    [Fact]
    public async Task Alterar_NomeDeOutroGenero_LancaErroENaoAltera()
    {
        // Arrange
        var genero = new Genero { Id = 1, Nome = "RPG" };

        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(genero);

        _generoRepositorioMock
            .Setup(r => r.ExisteComNomeAsync("RPG", 1))
            .ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.AlterarAsync(genero));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNomeDuplicado.Code, excecao.Erro.Code);

        _generoRepositorioMock.Verify(
            r => r.AlterarAsync(It.IsAny<Genero>()),
            Times.Never);
    }

    [Fact]
    public async Task Alterar_MantendoProprioNome_AceitaEGrava()
    {
        // Arrange
        var genero = new Genero { Id = 1, Nome = "RPG" };

        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(genero);

        // A checagem ignora o próprio gênero (passa o id), então não acha outro.
        _generoRepositorioMock
            .Setup(r => r.ExisteComNomeAsync("RPG", 1))
            .ReturnsAsync(false);

        // Act
        await _servico.AlterarAsync(genero);

        // Assert
        _generoRepositorioMock.Verify(
            r => r.AlterarAsync(genero),
            Times.Once);
    }

    [Fact]
    public async Task Excluir_GeneroComJogos_LancaErroENaoExclui()
    {
        // Arrange
        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(new Genero { Id = 1, Nome = "RPG" });

        _jogoGeneroRepositorioMock
            .Setup(r => r.ExisteComGeneroAsync(1))
            .ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.ExcluirAsync(1));

        // Assert
        Assert.Equal(BusinessErrors.GeneroPossuiJogos.Code, excecao.Erro.Code);

        _generoRepositorioMock.Verify(
            r => r.ExcluirAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task Excluir_GeneroInexistente_LancaNaoEncontradoENaoExclui()
    {
        // Arrange
        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(999))
            .ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.ExcluirAsync(999));

        // Assert
        Assert.Equal(BusinessErrors.GeneroNaoEncontrado.Code, excecao.Erro.Code);

        _generoRepositorioMock.Verify(
            r => r.ExcluirAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task Excluir_GeneroSemJogos_Exclui()
    {
        // Arrange
        _generoRepositorioMock
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(new Genero { Id = 1, Nome = "RPG" });

        _jogoGeneroRepositorioMock
            .Setup(r => r.ExisteComGeneroAsync(1))
            .ReturnsAsync(false);

        // Act
        await _servico.ExcluirAsync(1);

        // Assert
        _generoRepositorioMock.Verify(
            r => r.ExcluirAsync(1),
            Times.Once);
    }
}