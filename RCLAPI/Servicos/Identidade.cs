using System.Security.Claims;
using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O "cartão de identidade" que a app usa para se mostrar: um ClaimsPrincipal.
// É ele que o <AuthorizeView> lê (context.User): o nome, o email e os roles.
// As duas apps constroem-no da mesma maneira, a partir do que veio no login:
// a Web guarda-o no cookie, o MAUI cria-o sempre que alguém pergunta (EstadoAutenticacaoMaui).
// Atenção: isto NÃO é o token. A app não abre nem valida o JWT; quem o valida é a API.
public static class Identidade
{
    // O número da sessão (só na Web): a chave para encontrar o token na memória do servidor.
    public const string ClaimSessao = "sessao";

    // Ninguém entrou: uma identidade sem "tipo de autenticação" conta como anónima.
    public static ClaimsPrincipal Anonimo() => new(new ClaimsIdentity());

    public static ClaimsPrincipal De(SessaoDto sessao, string tipoAutenticacao, string? numero = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, sessao.UtilizadorId),
            new(ClaimTypes.Name, sessao.NomeCompleto),
            new(ClaimTypes.Email, sessao.Email)
        };
        claims.AddRange(sessao.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        if (numero is not null)
            claims.Add(new Claim(ClaimSessao, numero));

        // Com um tipo de autenticação ("Cookies", "MAUI"), IsAuthenticated passa a true.
        return new ClaimsPrincipal(new ClaimsIdentity(claims, tipoAutenticacao));
    }

    // "Ana Silva" → "Ana", para o "Olá, Ana" do topo.
    public static string PrimeiroNome(ClaimsPrincipal utilizador) =>
        (utilizador.Identity?.Name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
}
