using GestaoSeguros.ContratacaoService.Application.Interfaces;
using System.Net.Http.Json;

namespace GestaoSeguros.ContratacaoService.Infrastructure.Adaptador
{
    public class HttpPropostaServiceAdapter : IPropostaServiceAdapter
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HttpPropostaServiceAdapter(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<PropostaStatusDto?> GetPropostaStatusAsync(Guid propostaId)
        {
            var httpClient = _httpClientFactory.CreateClient("PropostaService");

            try
            {
                // O endpoint /api/propostas/{id} deve retornar o DTO com o Status
                var response = await httpClient.GetAsync($"api/propostas/{propostaId}");

                if (response.IsSuccessStatusCode)
                {
                    // Garantir que o PropostaService retorne um DTO compatível
                    var proposta = await response.Content.ReadFromJsonAsync<PropostaStatusDto>();
                    return proposta;
                }

                return null; // Retorna null se for 404 (Não encontrado)
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}
