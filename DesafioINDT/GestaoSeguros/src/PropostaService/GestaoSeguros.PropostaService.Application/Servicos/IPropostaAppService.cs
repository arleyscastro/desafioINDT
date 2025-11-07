using GestaoSeguros.PropostaService.Domain.Enumerador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoSeguros.PropostaService.Application.Servicos
{
    public record CriarPropostaInput(string NomeCliente, decimal ValorSeguro);
    public record PropostaOutput(Guid Id, string NomeCliente, decimal ValorSeguro, PropostaStatus Status);

    public interface IPropostaAppService
    {
        Task<PropostaOutput> CriarPropostaAsync(CriarPropostaInput input);
        Task<IEnumerable<PropostaOutput>> ListarPropostasAsync();
        Task AlterarStatusAsync(Guid id, PropostaStatus novoStatus);
        Task<PropostaOutput?> ObterPropostaPorIdAsync(Guid id);
    }
}
