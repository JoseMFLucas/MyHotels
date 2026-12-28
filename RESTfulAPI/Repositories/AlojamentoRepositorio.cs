using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public class AlojamentoRepositorio(AppDbContext contexto) : IAlojamentoRepositorio
    {
        // Projeção comum: carrega as três chaves estrangeiras e a morada,
        // que é o que o Mapper precisa para preencher os nomes nos DTOs.
        private IQueryable<Alojamento> Base() =>
            contexto.Alojamentos
                .Include(a => a.Categoria)
                .Include(a => a.TipoAlojamento)
                .Include(a => a.ModoDisponibilizacao)
                .Include(a => a.Morada);

        public async Task<List<Alojamento>> ObterTodosAsync() =>
            await Base().OrderBy(a => a.Nome).ToListAsync();

        /// <summary>
        /// Regra de negócio: só chegam ao cliente os alojamentos ativos,
        /// visíveis e disponíveis para reserva, de categorias ativas.
        /// </summary>
        public async Task<List<Alojamento>> ObterVisiveisAsync() =>
            await Base()
                .Where(a => a.Ativo && a.Visivel && a.Categoria!.Ativo && a.DisponivelParaReserva)
                .OrderBy(a => a.Nome)
                .ToListAsync();

        public async Task<List<Alojamento>> ObterPorCategoriaAsync(int categoriaId) =>
            await Base()
                .Where(a => a.CategoriaId == categoriaId && a.Ativo && a.Visivel && a.Categoria!.Ativo)
                .OrderBy(a => a.Nome)
                .ToListAsync();

        public async Task<List<Alojamento>> ObterPorTipoAsync(int tipoId) =>
            await Base()
                .Where(a => a.TipoAlojamentoId == tipoId && a.Ativo && a.Visivel && a.Categoria!.Ativo)
                .OrderBy(a => a.Nome)
                .ToListAsync();

        public async Task<List<Alojamento>> ObterEmDestaqueAsync() =>
            await Base()
                .Where(a => a.EmDestaque && a.Ativo && a.Visivel && a.Categoria!.Ativo)
                .ToListAsync();

        public async Task<Alojamento?> ObterPorIdAsync(int id) =>
            await Base().FirstOrDefaultAsync(a => a.Id == id);

        public async Task<List<Alojamento>> PesquisarAsync(string? texto, int? categoriaId,
            int? tipoId, decimal? precoMax, int? estrelas)
        {
            var consulta = Base().Where(a => a.Ativo && a.Visivel && a.Categoria!.Ativo);

            if (!string.IsNullOrWhiteSpace(texto))
            {
                consulta = consulta.Where(a =>
                    a.Nome.Contains(texto) || (a.Descricao != null && a.Descricao.Contains(texto)));
            }

            if (categoriaId is > 0)
            {
                consulta = consulta.Where(a => a.CategoriaId == categoriaId);
            }

            if (tipoId is > 0)
            {
                consulta = consulta.Where(a => a.TipoAlojamentoId == tipoId);
            }

            if (precoMax is > 0)
            {
                consulta = consulta.Where(a => a.PrecoNoite <= precoMax);
            }

            if (estrelas is > 0)
            {
                consulta = consulta.Where(a => a.Estrelas >= estrelas);
            }

            return await consulta.OrderBy(a => a.PrecoNoite).ToListAsync();
        }

        public async Task<Alojamento> AdicionarAsync(Alojamento alojamento)
        {
            contexto.Alojamentos.Add(alojamento);
            await contexto.SaveChangesAsync();
            return alojamento;
        }

        public async Task<bool> AtualizarAsync(Alojamento alojamento)
        {
            try
            {
                await contexto.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> ApagarAsync(int id)
        {
            var alojamento = await contexto.Alojamentos.FindAsync(id);

            if (alojamento is null)
            {
                return false;
            }

            contexto.Alojamentos.Remove(alojamento);

            try
            {
                await contexto.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> TemReservasAsync(int id) =>
            await contexto.ItensReserva.AnyAsync(i => i.AlojamentoId == id);
    }
}
