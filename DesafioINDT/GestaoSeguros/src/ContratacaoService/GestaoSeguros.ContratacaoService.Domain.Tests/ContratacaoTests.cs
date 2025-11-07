using GestaoSeguros.ContratacaoService.Domain.Entidades;

namespace GestaoSeguros.ContratacaoService.Domain.Tests
{
    public class ContratacaoTests
    {
        [Fact]
        public void Construtor_AoCriarContratacao_DeveAtribuirIdEPropostaIdCorretamente()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var dataAntes = DateTime.UtcNow;

            // Act
            var contratacao = new Contratacao(propostaId);

            // Assert
            Assert.NotEqual(Guid.Empty, contratacao.Id);
            Assert.Equal(propostaId, contratacao.PropostaId);
            Assert.True(contratacao.DataContratacao >= dataAntes);
        }
    }
}