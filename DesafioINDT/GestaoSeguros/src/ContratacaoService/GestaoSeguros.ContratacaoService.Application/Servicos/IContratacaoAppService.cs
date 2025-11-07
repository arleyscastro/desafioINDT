namespace GestaoSeguros.ContratacaoService.Application.Servicos
{
    public record ContratarInput(Guid PropostaId);

    public interface IContratacaoAppService
    {
        Task ContratarAsync(ContratarInput input);
    }
}
