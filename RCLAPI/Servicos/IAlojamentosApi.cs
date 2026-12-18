using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir sobre alojamentos.
public interface IAlojamentosApi
{
    // GET /api/alojamentos (com filtro opcional: ?categoriaId=2)
    Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(int? categoriaId = null);

    // GET /api/alojamentos/{id}
    Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id);
}
