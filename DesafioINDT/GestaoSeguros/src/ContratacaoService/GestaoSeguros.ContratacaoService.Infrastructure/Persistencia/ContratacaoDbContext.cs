using GestaoSeguros.ContratacaoService.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestaoSeguros.ContratacaoService.Infrastructure.Persistencia
{
    public class ContratacaoDbContext : DbContext
    {
        public ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options) : base(options) { }

        public DbSet<Contratacao> Contratacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contratacao>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.PropostaId).IsRequired();

                entity.HasIndex(e => e.PropostaId).IsUnique();

                entity.Property(e => e.DataContratacao).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
