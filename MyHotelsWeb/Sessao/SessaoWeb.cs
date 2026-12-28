using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using RCLAPI.Servicos;

namespace MyHotelsWeb.Sessao;

// A sessão na Web. O token está no cofre (ArmazemSessoes), na memória deste servidor;
// o número da gaveta está no cookie, e o ASP.NET Core já o pôs nas claims do utilizador.
// Scoped: uma por ligação do browser (separador).
public class SessaoWeb(
    AuthenticationStateProvider estadoAutenticacao,
    ArmazemSessoes armazem,
    NavigationManager navegacao) : ISessaoUtilizador
{
    // O número da gaveta, lido das claims do cookie (null: é um visitante).
    private async Task<string?> NumeroAsync()
    {
        var estado = await estadoAutenticacao.GetAuthenticationStateAsync();
        return estado.User.FindFirst(Identidade.ClaimSessao)?.Value;
    }

    public async Task<string?> ObterTokenAsync()
    {
        var numero = await NumeroAsync();
        return numero is null ? null : armazem.Obter(numero)?.Token;
    }

    public async Task TerminarAsync()
    {
        if (await NumeroAsync() is string numero)
            armazem.Remover(numero);

        // Neste separador passa a não haver ninguém: o topo volta a mostrar "Entrar".
        // O cookie ainda está no browser, mas no próximo pedido HTTP o ArmazemSessoes.ValidarCookieAsync
        // vê que a gaveta já não existe e apaga-o.
        if (estadoAutenticacao is IHostEnvironmentAuthenticationStateProvider anfitriao)
            anfitriao.SetAuthenticationState(Task.FromResult(new AuthenticationState(Identidade.Anonimo())));
    }

    // Sair: um pedido HTTP normal para /conta/sair (forceLoad: true), porque o cookie só se apaga
    // na resposta a um pedido HTTP. Um clique numa página interativa viaja pelo SignalR, sem resposta HTTP.
    public Task SairAsync()
    {
        navegacao.NavigateTo("conta/sair", forceLoad: true);
        return Task.CompletedTask;
    }
}
