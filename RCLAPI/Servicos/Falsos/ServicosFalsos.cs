using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// As três implementações "falsas": cumprem as MESMAS interfaces que as verdadeiras
// (IEstabelecimentosApi, IAlojamentosApi, ICategoriasApi), mas leem da classe DadosFalsos.
// As páginas não notam a diferença: pedem a interface e recebem um ResultadoApi, como sempre.
// Usam LINQ (Where, FirstOrDefault, OrderBy) sobre listas em memória, como a API fará sobre a base de dados.

public class EstabelecimentosFalsos : IEstabelecimentosApi
{
    public async Task<ResultadoApi<List<EstabelecimentoDto>>> ObterTodosAsync()
    {
        await DadosFalsos.Esperar();
        return ResultadoApi<List<EstabelecimentoDto>>.Ok(DadosFalsos.Hoteis.OrderBy(h => h.Nome).ToList());
    }

    public async Task<ResultadoApi<EstabelecimentoDto>> ObterAsync(int id)
    {
        await DadosFalsos.Esperar();
        var hotel = DadosFalsos.Hoteis.FirstOrDefault(h => h.Id == id);
        return hotel is null
            ? ResultadoApi<EstabelecimentoDto>.Falha("ESTABELECIMENTO_NAO_ENCONTRADO", MensagensErro.Traduzir("ESTABELECIMENTO_NAO_ENCONTRADO"))
            : ResultadoApi<EstabelecimentoDto>.Ok(hotel);
    }

    public async Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int estabelecimentoId)
    {
        await DadosFalsos.Esperar();
        var lista = DadosFalsos.Alojamentos.Where(a => a.Estabelecimento.Id == estabelecimentoId).ToList();
        return ResultadoApi<List<AlojamentoDto>>.Ok(lista);
    }
}

public class AlojamentosFalsos : IAlojamentosApi
{
    public async Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(int? categoriaId = null)
    {
        await DadosFalsos.Esperar();
        var lista = DadosFalsos.Alojamentos
            .Where(a => categoriaId == null || a.Categoria.Id == categoriaId)
            .ToList();
        return ResultadoApi<List<AlojamentoDto>>.Ok(lista);
    }

    public async Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id)
    {
        await DadosFalsos.Esperar();
        var alojamento = DadosFalsos.Alojamentos.FirstOrDefault(a => a.Id == id);
        return alojamento is null
            ? ResultadoApi<AlojamentoDto>.Falha("ALOJAMENTO_NAO_ENCONTRADO", MensagensErro.Traduzir("ALOJAMENTO_NAO_ENCONTRADO"))
            : ResultadoApi<AlojamentoDto>.Ok(alojamento);
    }
}

public class CategoriasFalsas : ICategoriasApi
{
    public async Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync()
    {
        await DadosFalsos.Esperar();
        return ResultadoApi<List<CategoriaDto>>.Ok(DadosFalsos.Categorias.OrderBy(c => c.Ordem).ToList());
    }
}
