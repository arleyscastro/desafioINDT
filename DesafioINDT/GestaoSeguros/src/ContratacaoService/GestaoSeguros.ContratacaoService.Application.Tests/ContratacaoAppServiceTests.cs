using GestaoSeguros.ContratacaoService.Application.Implementacao;
using GestaoSeguros.ContratacaoService.Application.Interfaces;
using GestaoSeguros.ContratacaoService.Application.Servicos;
using GestaoSeguros.ContratacaoService.Domain.Entidades;
using GestaoSeguros.ContratacaoService.Domain.Enumerador;
using Moq;

namespace GestaoSeguros.ContratacaoService.Application.Tests
{
    public class ContratacaoAppServiceTests
    {
        private readonly Mock<IContratacaoRepository> _repoMock;
        private readonly Mock<IPropostaServiceAdapter> _adapterMock;
        private readonly ContratacaoAppService _service;

        public ContratacaoAppServiceTests()
        {
            _repoMock = new Mock<IContratacaoRepository>();
            _adapterMock = new Mock<IPropostaServiceAdapter>();

            _service = new ContratacaoAppService(_repoMock.Object, _adapterMock.Object);
        }

        [Fact]
        public async Task ContratarAsync_QuandoPropostaJaContratada_DeveLancarInvalidOperationException()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var input = new ContratarInput(propostaId);

            // Configura o Mock do Repositório para encontrar uma contratação existente
            _repoMock
                .Setup(r => r.GetByPropostaIdAsync(propostaId))
                .ReturnsAsync(new Contratacao(propostaId)); // Retorna uma contratação

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.ContratarAsync(input)
            );

            Assert.Equal("Esta proposta já foi contratada.", ex.Message);

            // Garante que o serviço falhou rápido (não chamou o outro microserviço)
            _adapterMock.Verify(a => a.GetPropostaStatusAsync(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task ContratarAsync_QuandoPropostaNaoEstaAprovada_DeveLancarInvalidOperationException()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var input = new ContratarInput(propostaId);

            // Mock 1: Repositório (não foi contratada ainda)
            _repoMock
                .Setup(r => r.GetByPropostaIdAsync(propostaId))
                .ReturnsAsync((Contratacao)null);

            // Mock 2: Adapter (proposta está "EmAnalise")
            _adapterMock
                .Setup(a => a.GetPropostaStatusAsync(propostaId))
                .ReturnsAsync(new PropostaStatusDto(propostaId, PropostaStatus.EmAnalise));

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.ContratarAsync(input)
            );

            Assert.Contains("Não é possível contratar proposta com status: EmAnalise", ex.Message);
        }

        [Fact]
        public async Task ContratarAsync_QuandoFluxoFeliz_DeveSalvarNoRepositorio()
        {
            // Arrange (Fluxo Feliz)
            var propostaId = Guid.NewGuid();
            var input = new ContratarInput(propostaId);

            // Mock 1: Repositório (não foi contratada ainda)
            _repoMock
                .Setup(r => r.GetByPropostaIdAsync(propostaId))
                .ReturnsAsync((Contratacao)null);

            // Mock 2: Adapter (proposta está "Aprovada")
            _adapterMock
                .Setup(a => a.GetPropostaStatusAsync(propostaId))
                .ReturnsAsync(new PropostaStatusDto(propostaId, PropostaStatus.Aprovada));

            // Act
            await _service.ContratarAsync(input);

            // Assert
            // Verifica se o repositório foi chamado para salvar
            _repoMock.Verify(
                r => r.AddAsync(It.Is<Contratacao>(c => c.PropostaId == propostaId)),
                Times.Once
            );
        }
    }
}