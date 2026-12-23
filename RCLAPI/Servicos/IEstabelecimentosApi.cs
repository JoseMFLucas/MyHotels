using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir sobre hotéis.
// A página pede a interface (@inject IEstabelecimentosApi); não sabe se por trás
// há HTTP (EstabelecimentosApi) ou dados falsos (EstabelecimentosFalsos).
public interface IEstabelecimentosApi
{
    // GET /api/estabelecimentos
    Task<ResultadoApi<List<EstabelecimentoDto>>> ObterTodosAsync();

    // GET /api/estabelecimentos/{id}
    Task<ResultadoApi<EstabelecimentoDto>> ObterAsync(int id);

    // GET /api/estabelecimentos/{id}/alojamentos
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int estabelecimentoId);
}
