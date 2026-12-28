using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As listas para os filtros da página Alojamentos.
public interface ICategoriasApi
{
    // GET /api/Categorias: Hotel, Aparthotel, Pousada...
    Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync();

    // GET /api/lookups/tipos: as subcategorias (Quarto Duplo, Suite, Apartamento T1...).
    Task<ResultadoApi<List<CategoriaDto>>> ObterTiposAsync();
}
