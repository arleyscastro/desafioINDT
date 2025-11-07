using GestaoSeguros.ContratacaoService.Application.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GestaoSeguros.ContratacaoService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratacaoController : ControllerBase
    {
        private readonly IContratacaoAppService _contratacaoAppService;

        public ContratacaoController(IContratacaoAppService contratacaoAppService)
        {
            _contratacaoAppService = contratacaoAppService;
        }

        /// <summary>
        /// Efetua a contratação de uma proposta de seguro.
        /// </summary>
        /// <param name="input">Contém o ID da proposta a ser contratada.</param>
        /// <returns>Status 204 (NoContent) em sucesso.</returns>
        [HttpPost]
        public async Task<IActionResult> Contratar([FromBody] ContratarInput input)
        {
            try
            {
                // Delega 100% da lógica de negócio para a camada de Aplicação
                await _contratacaoAppService.ContratarAsync(input);

                // Retorna 204 NoContent, seguindo o padrão do AlterarStatus
                // (ideal para comandos CQS que retornam void).
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                // Erro 404: Proposta não encontrada no outro serviço.
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Erro 400: Regra de negócio violada
                // (Ex: "Proposta não está Aprovada" ou "Proposta já contratada").
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Erro 500: Erro inesperado (ex: banco offline)
                // (Opcional: Logar o ex.InnerException)
                return StatusCode(500, new { message = $"Ocorreu um erro interno: {ex.Message}" });
            }
        }
    }
}
