using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class AutenticacaoApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAutenticacaoApi
{
    public async Task<ResultadoApi> RegistarAsync(RegistarDto dados) =>
        await PostAsync<object>("api/Clientes/registar", dados);

    public Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados) =>
        PostAsync<SessaoDto>("api/Auth/login", dados);
}
