using GestaoSeguros.PropostaService.Domain.Entidades;
using GestaoSeguros.PropostaService.Domain.Enumerador;

namespace GestaoSeguros.PropostaService.Domain.Tests
{
    public class PropostaTests
    {
        private Proposta CriarPropostaValida()
        {
            return new Proposta("Cliente de Teste", 1000);
        }

        [Fact]
        public void Aprovar_QuandoPropostaEstaEmAnalise_DeveMudarStatusParaAprovada()
        {
            // Arrange (Organizar)
            var proposta = CriarPropostaValida();
            var statusOriginal = proposta.Status;

            // Act (Agir)
            proposta.Aprovar();

            // Assert (Verificar)
            Assert.Equal(PropostaStatus.EmAnalise, statusOriginal);
            Assert.Equal(PropostaStatus.Aprovada, proposta.Status);
        }

        [Fact]
        public void Rejeitar_QuandoPropostaEstaEmAnalise_DeveMudarStatusParaRejeitada()
        {
            // Arrange
            var proposta = CriarPropostaValida();

            // Act
            proposta.Rejeitar();

            // Assert
            Assert.Equal(PropostaStatus.Rejeitada, proposta.Status);
        }

        [Fact]
        public void Aprovar_QuandoPropostaJaEstaRejeitada_NaoDeveAlterarStatus()
        {
            // Arrange
            var proposta = CriarPropostaValida();
            proposta.Rejeitar(); // Status agora é Rejeitada
            var statusOriginal = proposta.Status;

            // Act
            proposta.Aprovar(); // Tentativa inválida de aprovar

            // Assert
            Assert.Equal(PropostaStatus.Rejeitada, statusOriginal);
            Assert.Equal(PropostaStatus.Rejeitada, proposta.Status); // Deve permanecer Rejeitada
        }

        [Fact]
        public void Rejeitar_QuandoPropostaJaEstaAprovada_NaoDeveAlterarStatus()
        {
            // Arrange
            var proposta = CriarPropostaValida();
            proposta.Aprovar(); // Status agora é Aprovada
            var statusOriginal = proposta.Status;

            // Act
            proposta.Rejeitar(); // Tentativa inválida de rejeitar

            // Assert
            Assert.Equal(PropostaStatus.Aprovada, statusOriginal);
            Assert.Equal(PropostaStatus.Aprovada, proposta.Status); // Deve permanecer Aprovada
        }
    }
}