using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers
{
    public static class AlojamentoMapper
    {
        public static AlojamentoDTO ParaDTO(Alojamento a)
        {
            var dto = new AlojamentoDTO
            {
                Id = a.Id,
                Nome = a.Nome,
                Descricao = a.Descricao,
                PrecoNoite = a.PrecoNoite,
                Stock = a.Stock,
                Estrelas = a.Estrelas,
                ImagemUrl = a.ImagemUrl,
                Ativo = a.Ativo,
                Visivel = a.Visivel,
                DisponivelParaReserva = a.DisponivelParaReserva,
                EmDestaque = a.EmDestaque,
                CategoriaId = a.CategoriaId,
                Categoria = a.Categoria?.Nome ?? string.Empty,
                TipoAlojamentoId = a.TipoAlojamentoId,
                TipoAlojamento = a.TipoAlojamento?.Nome ?? string.Empty,
                Capacidade = a.TipoAlojamento?.Capacidade ?? 0,
                ModoDisponibilizacaoId = a.ModoDisponibilizacaoId,
                ModoDisponibilizacao = a.ModoDisponibilizacao?.Nome ?? string.Empty,
                Desconto = a.ModoDisponibilizacao?.Desconto ?? 0,
                CancelamentoGratuito = a.ModoDisponibilizacao?.CancelamentoGratuito ?? false,
                MoradaId = a.MoradaId,
                Morada = a.Morada?.EnderecoCompleto
            };

            // O preço mostrado já leva o desconto do modo de disponibilização.
            dto.PrecoComDesconto = Math.Round(
                dto.PrecoNoite * (1 - dto.Desconto / 100m), 2);

            return dto;
        }

        public static void Aplica(AlojamentoCreateDTO dto, Alojamento a)
        {
            a.Nome = dto.Nome;
            a.Descricao = dto.Descricao;
            a.PrecoNoite = dto.PrecoNoite;
            a.Stock = dto.Stock;
            a.Estrelas = dto.Estrelas;
            a.ImagemUrl = dto.ImagemUrl;
            a.Ativo = dto.Ativo;
            a.Visivel = dto.Visivel;
            a.DisponivelParaReserva = dto.DisponivelParaReserva;
            a.EmDestaque = dto.EmDestaque;
            a.CategoriaId = dto.CategoriaId;
            a.TipoAlojamentoId = dto.TipoAlojamentoId;
            a.ModoDisponibilizacaoId = dto.ModoDisponibilizacaoId;
            a.MoradaId = dto.MoradaId;
        }
    }
}
