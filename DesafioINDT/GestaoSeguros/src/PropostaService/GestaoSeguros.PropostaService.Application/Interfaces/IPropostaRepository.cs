using GestaoSeguros.PropostaService.Domain.Entidades;

namespace GestaoSeguros.PropostaService.Application.Interfaces
{
    public interface IPropostaRepository
    {
        Task<Proposta?> GetByIdAsync(Guid id);
        Task<IEnumerable<Proposta>> GetAllAsync();
        Task AddAsync(Proposta proposta);
        Task UpdateAsync(Proposta proposta);
    }
}
