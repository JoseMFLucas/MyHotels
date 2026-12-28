using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public class CategoriaRepositorio(AppDbContext contexto) : ICategoriaRepositorio
    {
        public async Task<List<Categoria>> ObterTodasAsync() =>
            await contexto.Categorias
                .Include(c => c.Alojamentos)
                .Where(c => c.Ativo)
                .OrderBy(c => c.Nome)
                .ToListAsync();

        public async Task<Categoria?> ObterPorIdAsync(int id) =>
            await contexto.Categorias
                .Include(c => c.Alojamentos)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> ExisteNomeAsync(string nome, int? exceptoId = null) =>
            await contexto.Categorias.AnyAsync(c =>
                c.Nome == nome && (exceptoId == null || c.Id != exceptoId));

        public async Task<Categoria> AdicionarAsync(Categoria categoria)
        {
            contexto.Categorias.Add(categoria);
            await contexto.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> AtualizarAsync(Categoria categoria)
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
            var categoria = await contexto.Categorias.FindAsync(id);

            if (categoria is null)
            {
                return false;
            }

            contexto.Categorias.Remove(categoria);

            try
            {
                await contexto.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                // A FK está em Restrict: uma categoria com alojamentos não é apagada.
                contexto.Entry(categoria).State = EntityState.Unchanged;
                return false;
            }
        }

        public async Task<bool> TemAlojamentosAsync(int id) =>
            await contexto.Alojamentos.AnyAsync(a => a.CategoriaId == id);
    }
}
