using GestaoSeguros.PropostaService.Application.Interfaces;
using GestaoSeguros.PropostaService.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestaoSeguros.PropostaService.Infrastructure.Persistencia
{
    public class PropostaRepository : IPropostaRepository
    {
        private readonly PropostaDbContext _context;

        public PropostaRepository(PropostaDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Proposta proposta)
        {
            await _context.Propostas.AddAsync(proposta);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Proposta>> GetAllAsync()
        {
            return await _context.Propostas.AsNoTracking().ToListAsync();
        }

        public async Task<Proposta?> GetByIdAsync(Guid id)
        {
            return await _context.Propostas.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Proposta proposta)
        {
            _context.Propostas.Update(proposta);
            await _context.SaveChangesAsync();
        }
    }
}
