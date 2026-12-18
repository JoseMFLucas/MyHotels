using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class AlojamentosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAlojamentosApi
{
    public Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(int? categoriaId = null)
    {
        // Só se põe o filtro no endereço se vier.
        var endereco = categoriaId is null ? "api/alojamentos" : $"api/alojamentos?categoriaId={categoriaId}";
        return GetAsync<List<AlojamentoDto>>(endereco);
    }

    public Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id) =>
        GetAsync<AlojamentoDto>($"api/alojamentos/{id}");
}
