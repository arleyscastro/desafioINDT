using GestaoSeguros.ContratacaoService.Domain.Entidades;

namespace GestaoSeguros.ContratacaoService.Application.Interfaces
{
    public interface IContratacaoRepository
    {
        Task AddAsync(Contratacao contratacao);
        Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId);
    }
}
