using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir sobre categorias de alojamento.
public interface ICategoriasApi
{
    // GET /api/categorias
    Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync();
}
