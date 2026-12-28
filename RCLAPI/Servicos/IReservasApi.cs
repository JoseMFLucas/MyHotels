using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As reservas do cliente com sessão iniciada. Todos os pedidos levam o token JWT:
// é por ele que a API sabe de quem são as reservas.
public interface IReservasApi
{
    // POST /api/Reservas: cria uma reserva, no estado "Pendente".
    Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados);

    // GET /api/Reservas/minhas: o histórico do cliente.
    Task<ResultadoApi<List<ReservaDto>>> ListarAsync();

    // GET /api/Reservas/{id}
    Task<ResultadoApi<ReservaDto>> ObterAsync(int id);

    // POST /api/Reservas/{id}/pagar: pagamento simulado. Só funciona se o hotel já confirmou.
    Task<ResultadoApi<ReservaDto>> PagarAsync(int id, PagamentoDto pagamento);
}
