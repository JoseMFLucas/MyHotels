using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services
{
    public class LookupsService(ITipoAlojamentoRepositorio tipos, IModoRepositorio modos)
        : ILookupsService
    {
        public async Task<Resultado<List<TipoAlojamentoDTO>>> ObterTiposAsync()
        {
            var lista = await tipos.ObterTodosAsync();

            return Resultado<List<TipoAlojamentoDTO>>.Ok(lista.Select(t => new TipoAlojamentoDTO
            {
                Id = t.Id,
                Nome = t.Nome,
                Descricao = t.Descricao,
                Capacidade = t.Capacidade,
                Estrelas = t.Estrelas
            }).ToList());
        }

        public async Task<Resultado<List<ModoDisponibilizacaoDTO>>> ObterModosAsync()
        {
            var lista = await modos.ObterTodosAsync();

            return Resultado<List<ModoDisponibilizacaoDTO>>.Ok(lista.Select(m => new ModoDisponibilizacaoDTO
            {
                Id = m.Id,
                Nome = m.Nome,
                Descricao = m.Descricao,
                Desconto = m.Desconto,
                CancelamentoGratuito = m.CancelamentoGratuito
            }).ToList());
        }
    }
}
