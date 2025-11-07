using GestaoSeguros.ContratacaoService.Application.Interfaces;
using GestaoSeguros.ContratacaoService.Application.Servicos;
using GestaoSeguros.ContratacaoService.Domain.Entidades;
using GestaoSeguros.ContratacaoService.Domain.Enumerador;

namespace GestaoSeguros.ContratacaoService.Application.Implementacao
{
    public class ContratacaoAppService : IContratacaoAppService
    {
        private readonly IContratacaoRepository _contratacaoRepository;
        private readonly IPropostaServiceAdapter _propostaServiceAdapter;

        public ContratacaoAppService(IContratacaoRepository contratacaoRepository, IPropostaServiceAdapter propostaServiceAdapter)
        {
            _contratacaoRepository = contratacaoRepository;
            _propostaServiceAdapter = propostaServiceAdapter;
        }

        public async Task ContratarAsync(ContratarInput input)
        {
            // 1. Regra de negócio: Verificar se já foi contratada
            var existente = await _contratacaoRepository.GetByPropostaIdAsync(input.PropostaId);
            if (existente != null)
            {
                throw new InvalidOperationException("Esta proposta já foi contratada.");
            }

            // 2. Comunicar com PropostaService (via Adapter)
            var propostaStatus = await _propostaServiceAdapter.GetPropostaStatusAsync(input.PropostaId);

            if (propostaStatus == null)
            {
                throw new KeyNotFoundException("Proposta não encontrada no serviço de propostas.");
            }

            // 3. Regra de negócio: Só pode contratar se "Aprovada"
            if (propostaStatus.Status != PropostaStatus.Aprovada)
            {
                throw new InvalidOperationException($"Não é possível contratar proposta com status: {propostaStatus.Status}");
            }

            // 4. Efetivar a contratação
            var contratacao = new Contratacao(input.PropostaId);
            await _contratacaoRepository.AddAsync(contratacao);
        }
    }
}
