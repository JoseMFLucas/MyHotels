using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers
{
    /// <summary>
    /// Converte entidade ↔ DTO. É o único sítio onde esta conversão acontece,
    /// e é chamado dentro do Service (a fronteira DTO/entidade é o Service).
    /// </summary>
    public static class CategoriaMapper
    {
        public static CategoriaDTO ParaDTO(Categoria categoria) => new()
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao,
            ImagemUrl = categoria.ImagemUrl,
            TotalAlojamentos = categoria.Alojamentos?.Count ?? 0
        };

        public static Categoria ParaEntidade(CategoriaCreateDTO dto) => new()
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            ImagemUrl = dto.ImagemUrl
        };

        public static void Aplica(CategoriaCreateDTO dto, Categoria categoria)
        {
            categoria.Nome = dto.Nome;
            categoria.Descricao = dto.Descricao;
            categoria.ImagemUrl = dto.ImagemUrl;
        }
    }
}
