using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public class TipoAlojamentoRepositorio(AppDbContext contexto) : ITipoAlojamentoRepositorio
    {
        public async Task<List<TipoAlojamento>> ObterTodosAsync() =>
            await contexto.TiposAlojamento.OrderBy(t => t.Nome).ToListAsync();

        public async Task<TipoAlojamento?> ObterPorIdAsync(int id) =>
            await contexto.TiposAlojamento.FirstOrDefaultAsync(t => t.Id == id);
    }

    public class ModoRepositorio(AppDbContext contexto) : IModoRepositorio
    {
        public async Task<List<ModoDisponibilizacao>> ObterTodosAsync() =>
            await contexto.ModosDisponibilizacao.OrderBy(m => m.Nome).ToListAsync();
    }

    public class ReservaRepositorio(AppDbContext contexto) : IReservaRepositorio
    {
        private IQueryable<Reserva> Base() =>
            contexto.Reservas
                .Include(r => r.Itens).ThenInclude(i => i.Alojamento)
                .Include(r => r.Cliente).ThenInclude(c => c!.Morada)
                .Include(r => r.Recibo);

        public async Task<List<Reserva>> ObterTodasAsync() =>
            await Base().OrderByDescending(r => r.DataReserva).ToListAsync();

        public async Task<List<Reserva>> ObterDoClienteAsync(string clienteId) =>
            await Base()
                .Where(r => r.ClienteId == clienteId)
                .OrderByDescending(r => r.DataReserva)
                .ToListAsync();

        public async Task<Reserva?> ObterPorIdAsync(int id) =>
            await Base().FirstOrDefaultAsync(r => r.Id == id);

        public async Task<Reserva> AdicionarAsync(Reserva reserva)
        {
            contexto.Reservas.Add(reserva);
            await contexto.SaveChangesAsync();
            return reserva;
        }

        public async Task<bool> AtualizarAsync(Reserva reserva)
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

        public async Task<Recibo?> ObterReciboAsync(int reservaId) =>
            await contexto.Recibos
                .Include(r => r.Reserva)
                .FirstOrDefaultAsync(r => r.ReservaId == reservaId);

        public async Task<Recibo> AdicionarReciboAsync(Recibo recibo)
        {
            contexto.Recibos.Add(recibo);
            await contexto.SaveChangesAsync();
            return recibo;
        }
    }

    public class ClienteRepositorio(AppDbContext contexto) : IClienteRepositorio
    {
        public async Task<ApplicationUser?> ObterPorIdAsync(string id) =>
            await contexto.Users
                .Include(u => u.Morada)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<ApplicationUser?> ObterPorEmailAsync(string email) =>
            await contexto.Users
                .Include(u => u.Morada)
                .FirstOrDefaultAsync(u => u.Email == email);

        public async Task<bool> AtualizarAsync(ApplicationUser utilizador)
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
    }
}
