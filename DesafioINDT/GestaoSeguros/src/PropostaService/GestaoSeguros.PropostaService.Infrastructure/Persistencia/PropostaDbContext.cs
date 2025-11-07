using GestaoSeguros.PropostaService.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestaoSeguros.PropostaService.Infrastructure.Persistencia
{
    public class PropostaDbContext : DbContext
    {
        public PropostaDbContext(DbContextOptions<PropostaDbContext> options) : base(options) { }

        public DbSet<Proposta> Propostas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Proposta>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NomeCliente).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ValorSeguro).HasColumnType("decimal(18,2)");

                entity.Property(e => e.Status)
                    .HasConversion<string>()
                    .HasMaxLength(50);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
