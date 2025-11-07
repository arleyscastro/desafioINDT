using GestaoSeguros.PropostaService.Application.Servicos;
using GestaoSeguros.PropostaService.Domain.Enumerador;
using Microsoft.AspNetCore.Mvc;

namespace GestaoSeguros.PropostaService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostasController : ControllerBase
    {
        private readonly IPropostaAppService _propostaAppService;

        public PropostasController(IPropostaAppService propostaAppService)
        {
            _propostaAppService = propostaAppService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarProposta([FromBody] CriarPropostaInput input)
        {
            var proposta = await _propostaAppService.CriarPropostaAsync(input);
            return CreatedAtAction(nameof(ObterProposta), new { id = proposta.Id }, proposta);
        }

        [HttpGet]
        public async Task<IActionResult> ListarPropostas()
        {
            var propostas = await _propostaAppService.ListarPropostasAsync();
            return Ok(propostas);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterProposta(Guid id)
        {
            var proposta = await _propostaAppService.ObterPropostaPorIdAsync(id);
            return proposta == null ? NotFound() : Ok(proposta);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> AlterarStatus(Guid id, [FromBody] PropostaStatus novoStatus)
        {
            try
            {
                await _propostaAppService.AlterarStatusAsync(id, novoStatus);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
