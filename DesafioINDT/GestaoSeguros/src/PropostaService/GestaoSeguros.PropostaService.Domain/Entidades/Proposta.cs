using GestaoSeguros.PropostaService.Domain.Enumerador;

namespace GestaoSeguros.PropostaService.Domain.Entidades
{
    public class Proposta
    {
        public Guid Id { get; private set; }
        public string NomeCliente { get; private set; }
        public decimal ValorSeguro { get; private set; }
        public PropostaStatus Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public Proposta(string nomeCliente, decimal valorSeguro)
        {
            Id = Guid.NewGuid();
            NomeCliente = nomeCliente;
            ValorSeguro = valorSeguro;
            Status = PropostaStatus.EmAnalise; // Regra de negócio: sempre começa "Em Análise"
            DataCriacao = DateTime.UtcNow;
        }

        private Proposta() {
        }

        public void Aprovar()
        {
            if (Status == PropostaStatus.EmAnalise)
            {
                Status = PropostaStatus.Aprovada;
            }
        }

        public void Rejeitar()
        {
            if (Status == PropostaStatus.EmAnalise)
            {
                Status = PropostaStatus.Rejeitada;
            }
        }
    }
}
