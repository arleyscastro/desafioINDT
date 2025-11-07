using GestaoSeguros.PropostaService.Application.Interfaces;
using GestaoSeguros.PropostaService.Application.Servicos;
using GestaoSeguros.PropostaService.Domain.Entidades;
using GestaoSeguros.PropostaService.Domain.Enumerador;

namespace GestaoSeguros.PropostaService.Application.Implementacao
{
    public class PropostaAppService : IPropostaAppService
    {
        private readonly IPropostaRepository _propostaRepository;

        public PropostaAppService(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository; // Injeção de Dependência (SOLID)
        }

        public async Task<PropostaOutput> CriarPropostaAsync(CriarPropostaInput input)
        {
            var proposta = new Proposta(input.NomeCliente, input.ValorSeguro);

            await _propostaRepository.AddAsync(proposta);

            return new PropostaOutput(proposta.Id, proposta.NomeCliente, proposta.ValorSeguro, proposta.Status);
        }

        public async Task AlterarStatusAsync(Guid id, PropostaStatus novoStatus)
        {
            var proposta = await _propostaRepository.GetByIdAsync(id);

            if (proposta == null) throw new KeyNotFoundException("Proposta não encontrada");

            // Regra de negócio é chamada na entidade (DDD)
            switch (novoStatus)
            {
                case PropostaStatus.Aprovada:
                    proposta.Aprovar();
                    break;
                case PropostaStatus.Rejeitada:
                    proposta.Rejeitar();
                    break;
                    // "EmAnalise" não pode ser setado manualmente após a criação
            }

            await _propostaRepository.UpdateAsync(proposta);
        }

        public async Task<IEnumerable<PropostaOutput>> ListarPropostasAsync()
        {
            var propostas = await _propostaRepository.GetAllAsync();
            return propostas.Select(p => new PropostaOutput(p.Id, p.NomeCliente, p.ValorSeguro, p.Status));
        }

        public async Task<PropostaOutput?> ObterPropostaPorIdAsync(Guid id)
        {
            var proposta = await _propostaRepository.GetByIdAsync(id);
            if (proposta == null) return null;
            return new PropostaOutput(proposta.Id, proposta.NomeCliente, proposta.ValorSeguro, proposta.Status);
        }
    }
}
