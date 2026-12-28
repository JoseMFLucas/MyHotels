using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    /// <summary>
    /// A única camada que fala com o EF Core. Devolve null quando não encontra,
    /// e false quando a base de dados recusa — nunca DTOs, nunca HTTP.
    /// </summary>
    public interface ICategoriaRepositorio
    {
        Task<List<Categoria>> ObterTodasAsync();
        Task<Categoria?> ObterPorIdAsync(int id);
        Task<bool> ExisteNomeAsync(string nome, int? exceptoId = null);
        Task<Categoria> AdicionarAsync(Categoria categoria);
        Task<bool> AtualizarAsync(Categoria categoria);
        Task<bool> ApagarAsync(int id);
        Task<bool> TemAlojamentosAsync(int id);
    }

    public interface IAlojamentoRepositorio
    {
        Task<List<Alojamento>> ObterTodosAsync();
        Task<List<Alojamento>> ObterVisiveisAsync();
        Task<List<Alojamento>> ObterPorCategoriaAsync(int categoriaId);
        Task<List<Alojamento>> ObterPorTipoAsync(int tipoId);
        Task<List<Alojamento>> ObterEmDestaqueAsync();
        Task<Alojamento?> ObterPorIdAsync(int id);
        Task<List<Alojamento>> PesquisarAsync(string? texto, int? categoriaId,
            int? tipoId, decimal? precoMax, int? estrelas);
        Task<Alojamento> AdicionarAsync(Alojamento alojamento);
        Task<bool> AtualizarAsync(Alojamento alojamento);
        Task<bool> ApagarAsync(int id);
        Task<bool> TemReservasAsync(int id);
    }

    public interface ITipoAlojamentoRepositorio
    {
        Task<List<TipoAlojamento>> ObterTodosAsync();
        Task<TipoAlojamento?> ObterPorIdAsync(int id);
    }

    public interface IModoRepositorio
    {
        Task<List<ModoDisponibilizacao>> ObterTodosAsync();
    }

    public interface IReservaRepositorio
    {
        Task<List<Reserva>> ObterTodasAsync();
        Task<List<Reserva>> ObterDoClienteAsync(string clienteId);
        Task<Reserva?> ObterPorIdAsync(int id);
        Task<Reserva> AdicionarAsync(Reserva reserva);
        Task<bool> AtualizarAsync(Reserva reserva);
        Task<Recibo?> ObterReciboAsync(int reservaId);
        Task<Recibo> AdicionarReciboAsync(Recibo recibo);
    }

    public interface IClienteRepositorio
    {
        Task<ApplicationUser?> ObterPorIdAsync(string id);
        Task<ApplicationUser?> ObterPorEmailAsync(string email);
        Task<bool> AtualizarAsync(ApplicationUser utilizador);
    }
}
