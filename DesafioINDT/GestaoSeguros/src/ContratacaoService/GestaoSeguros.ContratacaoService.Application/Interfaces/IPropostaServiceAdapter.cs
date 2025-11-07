using GestaoSeguros.ContratacaoService.Domain.Enumerador;

namespace GestaoSeguros.ContratacaoService.Application.Interfaces
{
    public record PropostaStatusDto(Guid Id, PropostaStatus Status);

    public interface IPropostaServiceAdapter
    {
        Task<PropostaStatusDto?> GetPropostaStatusAsync(Guid propostaId);
    }
}
