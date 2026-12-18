using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// A implementação "a sério": cada método é um pedido à API, feito pela ApiClienteBase.
// Só se usa quando a API existir (AppConfig.UsarDadosFalsos = false).
public class EstabelecimentosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IEstabelecimentosApi
{
    public Task<ResultadoApi<List<EstabelecimentoDto>>> ObterTodosAsync() =>
        GetAsync<List<EstabelecimentoDto>>("api/estabelecimentos");

    public Task<ResultadoApi<EstabelecimentoDto>> ObterAsync(int id) =>
        GetAsync<EstabelecimentoDto>($"api/estabelecimentos/{id}");

    public Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int estabelecimentoId) =>
        GetAsync<List<AlojamentoDto>>($"api/estabelecimentos/{estabelecimentoId}/alojamentos");
}
