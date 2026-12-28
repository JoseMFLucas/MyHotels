using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// A implementação a sério: cada método é um pedido HTTP à API, feito pela ApiClienteBase.
// Só se usa com AppConfig.UsarDadosFalsos = false.
public class AlojamentosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAlojamentosApi
{
    public Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync() =>
        GetAsync<List<AlojamentoDto>>("api/Alojamentos");

    public Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id) =>
        GetAsync<AlojamentoDto>($"api/Alojamentos/{id}");

    public Task<ResultadoApi<AlojamentoDto>> ObterDestaqueAsync() =>
        GetAsync<AlojamentoDto>("api/Alojamentos/destaque");
}
