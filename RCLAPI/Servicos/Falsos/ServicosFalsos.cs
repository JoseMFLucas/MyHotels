using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// As implementações "falsas": cumprem as MESMAS interfaces que as verdadeiras, mas leem da classe DadosFalsos.
// As páginas não notam a diferença: pedem a interface e recebem um ResultadoApi, como sempre.

public class AlojamentosFalsos : IAlojamentosApi
{
    public async Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync()
    {
        await DadosFalsos.Esperar();
        return ResultadoApi<List<AlojamentoDto>>.Ok(DadosFalsos.Alojamentos.OrderBy(a => a.PrecoNoite).ToList());
    }

    public async Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id)
    {
        await DadosFalsos.Esperar();
        var alojamento = DadosFalsos.Alojamentos.FirstOrDefault(a => a.Id == id);
        return alojamento is null
            ? ResultadoApi<AlojamentoDto>.Falha("NAO_ENCONTRADO", MensagensErro.Traduzir("NAO_ENCONTRADO"))
            : ResultadoApi<AlojamentoDto>.Ok(alojamento);
    }

    public async Task<ResultadoApi<AlojamentoDto>> ObterDestaqueAsync()
    {
        await DadosFalsos.Esperar();
        var disponiveis = DadosFalsos.Alojamentos.Where(a => a.PodeReservar).ToList();
        return ResultadoApi<AlojamentoDto>.Ok(disponiveis[Random.Shared.Next(disponiveis.Count)]);
    }
}

public class CategoriasFalsas : ICategoriasApi
{
    public async Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync()
    {
        await DadosFalsos.Esperar();
        return ResultadoApi<List<CategoriaDto>>.Ok(DadosFalsos.Categorias);
    }

    public async Task<ResultadoApi<List<CategoriaDto>>> ObterTiposAsync()
    {
        await DadosFalsos.Esperar();
        return ResultadoApi<List<CategoriaDto>>.Ok(DadosFalsos.Tipos);
    }
}
