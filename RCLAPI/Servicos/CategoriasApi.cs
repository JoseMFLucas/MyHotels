using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class CategoriasApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), ICategoriasApi
{
    public Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync() =>
        GetAsync<List<CategoriaDto>>("api/Categorias");

    public Task<ResultadoApi<List<CategoriaDto>>> ObterTiposAsync() =>
        GetAsync<List<CategoriaDto>>("api/lookups/tipos");
}
