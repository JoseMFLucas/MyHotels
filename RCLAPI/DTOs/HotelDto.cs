namespace RCLAPI.DTOs;

// Um hotel, para o 1.º friso da Home. Não vem da API: constrói-se a partir dos alojamentos,
// juntando os que têm o mesmo hotel no nome.
public record HotelDto(string Nome, string Categoria, int Estrelas, string? ImagemUrl)
{
    // LINQ: GroupBy junta os alojamentos por hotel; de cada grupo faz-se um HotelDto.
    public static List<HotelDto> DeAlojamentos(IEnumerable<AlojamentoDto> alojamentos) =>
        alojamentos
            .GroupBy(a => a.Hotel)
            .Select(grupo => new HotelDto(
                grupo.Key,
                grupo.First().Categoria,
                grupo.Max(a => a.Estrelas),
                grupo.First().ImagemUrl))
            .OrderBy(h => h.Nome)
            .ToList();
}
