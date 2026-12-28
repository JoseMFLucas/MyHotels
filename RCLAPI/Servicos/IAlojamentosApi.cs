using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir sobre alojamentos.
// A página pede a interface (@inject IAlojamentosApi); não sabe se por trás
// há HTTP (AlojamentosApi) ou dados inventados (AlojamentosFalsos).
public interface IAlojamentosApi
{
    // GET /api/Alojamentos: todos os que estão visíveis para os clientes.
    Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync();

    // GET /api/Alojamentos/{id}
    Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id);

    // GET /api/Alojamentos/destaque: um, escolhido ao acaso pela API.
    Task<ResultadoApi<AlojamentoDto>> ObterDestaqueAsync();
}
