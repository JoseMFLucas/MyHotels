using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Criar conta e entrar. Nenhum destes pedidos leva token: ainda não há.
public interface IAutenticacaoApi
{
    // POST /api/Clientes/registar: cria a conta de Cliente, no estado "Pendente".
    // Só entra depois de um funcionário a aprovar, na app de gestão.
    Task<ResultadoApi> RegistarAsync(RegistarDto dados);

    // POST /api/Auth/login: o token JWT e o utilizador.
    Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados);
}
