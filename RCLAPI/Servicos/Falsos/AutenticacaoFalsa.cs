using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// As contas, sem API. Cumpre a mesma interface e as mesmas regras:
// quem se regista fica pendente e só entra depois de ser aprovado.
public class AutenticacaoFalsa : IAutenticacaoApi
{
    public async Task<ResultadoApi> RegistarAsync(RegistarDto dados)
    {
        await DadosFalsos.Esperar();
        lock (DadosFalsos.Trinco)
        {
            if (Procurar(dados.Email) is not null)
                return ResultadoApi.Falha("CONFLITO", $"Já existe uma conta com o email {dados.Email}.");

            DadosFalsos.Contas.Add(new ContaFalsa(dados.Email, dados.Password, dados.NomeCompleto, dados.NIF,
                $"{dados.Rua}, {dados.Numero}, {dados.CodigoPostal} {dados.Localidade}", Aprovada: false));
            return ResultadoApi.Ok();
        }
    }

    public async Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados)
    {
        await DadosFalsos.Esperar();
        lock (DadosFalsos.Trinco)
        {
            var conta = Procurar(dados.Email);

            // A mesma mensagem para os dois casos: não se diz a um estranho que emails têm conta.
            if (conta is null || conta.Password != dados.Password)
                return ResultadoApi<SessaoDto>.Falha("DADOS_INVALIDOS", "Email ou palavra-passe incorretos.");
            if (!conta.Aprovada)
                return ResultadoApi<SessaoDto>.Falha("REGRA_NEGOCIO", "O teu registo ainda está pendente de aprovação pela equipa MyHotels.");

            var token = Guid.NewGuid().ToString();
            DadosFalsos.Sessoes[token] = conta;
            return ResultadoApi<SessaoDto>.Ok(
                new SessaoDto(token, DateTime.UtcNow.AddHours(8), conta.Email, conta.Nome, conta.Email, ["Cliente"]));
        }
    }

    private static ContaFalsa? Procurar(string email) =>
        DadosFalsos.Contas.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}
