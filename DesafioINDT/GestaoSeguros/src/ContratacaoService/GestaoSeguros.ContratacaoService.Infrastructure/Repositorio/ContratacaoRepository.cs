using GestaoSeguros.ContratacaoService.Application.Interfaces;
using GestaoSeguros.ContratacaoService.Domain.Entidades;
using GestaoSeguros.ContratacaoService.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace GestaoSeguros.ContratacaoService.Infrastructure.Repositorio
{
    public class ContratacaoRepository : IContratacaoRepository
    {
        private readonly ContratacaoDbContext _context;

        public ContratacaoRepository(ContratacaoDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Contratacao contratacao)
        {
            await _context.Contratacoes.AddAsync(contratacao);
            await _context.SaveChangesAsync();
        }

        public async Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId)
        {
            return await _context.Contratacoes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.PropostaId == propostaId);
        }
    }
}
