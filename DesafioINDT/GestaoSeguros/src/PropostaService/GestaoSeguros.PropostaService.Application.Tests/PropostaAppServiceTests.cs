using GestaoSeguros.PropostaService.Application.Implementacao;
using GestaoSeguros.PropostaService.Application.Interfaces;
using GestaoSeguros.PropostaService.Application.Servicos;
using GestaoSeguros.PropostaService.Domain.Entidades;
using GestaoSeguros.PropostaService.Domain.Enumerador;
using Moq;

namespace GestaoSeguros.PropostaService.Application.Tests
{
    public class PropostaAppServiceTests
    {
        private readonly Mock<IPropostaRepository> _repositoryMock;
        private readonly PropostaAppService _appService;

        public PropostaAppServiceTests()
        {
            // Criamos um "Mock" (simulador) da porta do repositório
            _repositoryMock = new Mock<IPropostaRepository>();

            // Injetamos o Mock no serviço de aplicação
            _appService = new PropostaAppService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CriarPropostaAsync_QuandoChamado_DeveAdicionarAoRepositorio()
        {
            // Arrange
            var input = new CriarPropostaInput("Cliente Novo", 5000);

            // Act
            var result = await _appService.CriarPropostaAsync(input);

            // Assert
            // 1. O resultado (DTO) deve ser válido
            Assert.NotNull(result);
            Assert.Equal(input.NomeCliente, result.NomeCliente);
            Assert.Equal(PropostaStatus.EmAnalise, result.Status); // Garante a regra de negócio

            // 2. O mock deve ter sido chamado (Verifica se o AddAsync foi chamado 1 vez)
            _repositoryMock.Verify(
                repo => repo.AddAsync(It.Is<Proposta>(p => p.NomeCliente == input.NomeCliente)),
                Times.Once
            );
        }

        [Fact]
        public async Task AlterarStatusAsync_QuandoPropostaNaoExiste_DeveLancarKeyNotFoundException()
        {
            // Arrange
            var idInexistente = Guid.NewGuid();

            // Configuramos o mock para retornar 'null' quando GetByIdAsync for chamado
            _repositoryMock
                .Setup(repo => repo.GetByIdAsync(idInexistente))
                .ReturnsAsync((Proposta)null); // Retorna null

            // Act & Assert
            // Verificamos se o serviço lança a exceção esperada
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _appService.AlterarStatusAsync(idInexistente, PropostaStatus.Aprovada)
            );
        }

        [Fact]
        public async Task AlterarStatusAsync_QuandoPropostaExiste_DeveChamarAprovarEAtualizarRepositorio()
        {
            // Arrange
            var idExistente = Guid.NewGuid();
            // Precisamos de uma entidade real para o mock retornar
            var proposta = new Proposta("Cliente Antigo", 123); // Status: EmAnalise

            // Configuramos o mock para encontrar a proposta
            _repositoryMock
                .Setup(repo => repo.GetByIdAsync(idExistente))
                .ReturnsAsync(proposta);

            // Act
            await _appService.AlterarStatusAsync(idExistente, PropostaStatus.Aprovada);

            // Assert
            // 1. A entidade (que veio do mock) deve ter seu status alterado
            Assert.Equal(PropostaStatus.Aprovada, proposta.Status);

            // 2. O mock deve ter sido chamado para salvar a entidade modificada
            _repositoryMock.Verify(
                repo => repo.UpdateAsync(proposta), // Verifica se o Update foi chamado com a entidade
                Times.Once
            );
        }
    }
}