using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Recebe a sessão e passa-a à ApiClienteBase, que junta o token a cada pedido.
// Por isso, aqui não há uma única linha sobre tokens.
public class ReservasApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IReservasApi
{
    public Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados) =>
        PostAsync<ReservaDto>("api/Reservas", dados);

    public Task<ResultadoApi<List<ReservaDto>>> ListarAsync() =>
        GetAsync<List<ReservaDto>>("api/Reservas/minhas");

    public Task<ResultadoApi<ReservaDto>> ObterAsync(int id) =>
        GetAsync<ReservaDto>($"api/Reservas/{id}");

    public Task<ResultadoApi<ReservaDto>> PagarAsync(int id, PagamentoDto pagamento) =>
        PostAsync<ReservaDto>($"api/Reservas/{id}/pagar", pagamento);
}
