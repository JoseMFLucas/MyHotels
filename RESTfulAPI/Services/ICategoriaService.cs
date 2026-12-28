using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;

namespace RESTfulAPI.Services
{
    /// <summary>
    /// A fronteira entre DTOs (acima) e entidades (abaixo). Aplica as regras
    /// de negócio e devolve um Resultado — não conhece status codes HTTP.
    /// </summary>
    public interface ICategoriaService
    {
        Task<Resultado<List<CategoriaDTO>>> ObterTodasAsync();
        Task<Resultado<CategoriaDTO>> ObterPorIdAsync(int id);
        Task<Resultado<CategoriaDTO>> CriarAsync(CategoriaCreateDTO dto);
        Task<Resultado<CategoriaDTO>> AtualizarAsync(int id, CategoriaCreateDTO dto);
        Task<Resultado<bool>> ApagarAsync(int id);
    }

    public interface IAlojamentoService
    {
        Task<Resultado<List<AlojamentoDTO>>> ObterTodosAsync(string? texto, int? categoriaId,
            int? tipoId, decimal? precoMax, int? estrelas);
        Task<Resultado<List<AlojamentoDTO>>> ObterPorCategoriaAsync(int categoriaId);
        Task<Resultado<List<AlojamentoDTO>>> ObterPorTipoAsync(int tipoId);
        Task<Resultado<AlojamentoDTO>> ObterDestaqueAsync();
        Task<Resultado<AlojamentoDTO>> ObterPorIdAsync(int id);
        Task<Resultado<AlojamentoDTO>> CriarAsync(AlojamentoCreateDTO dto);
        Task<Resultado<AlojamentoDTO>> AtualizarAsync(int id, AlojamentoCreateDTO dto);
        Task<Resultado<AlojamentoDTO>> AlterarDisponibilidadeAsync(int id, bool ativo, bool visivel);
        Task<Resultado<bool>> ApagarAsync(int id);
    }

    public interface ILookupsService
    {
        Task<Resultado<List<TipoAlojamentoDTO>>> ObterTiposAsync();
        Task<Resultado<List<ModoDisponibilizacaoDTO>>> ObterModosAsync();
    }

    public interface IReservaService
    {
        Task<Resultado<List<ReservaDTO>>> ObterDoClienteAsync(string clienteId);
        Task<Resultado<ReservaDTO>> ObterPorIdAsync(int id);
        Task<Resultado<ReservaDTO>> CriarAsync(string clienteId, ReservaCreateDTO dto);
        Task<Resultado<ReservaDTO>> PagarAsync(int reservaId, string clienteId, PagamentoDTO dto);
        Task<Resultado<ReciboDTO>> ObterReciboAsync(int reservaId, string clienteId);
    }

    public interface IClienteService
    {
        Task<Resultado<ClienteDTO>> RegistarAsync(ClienteRegistoDTO dto);
        Task<Resultado<ClienteDTO>> ObterAsync(string id);
    }
}
