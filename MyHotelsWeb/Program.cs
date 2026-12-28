using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyHotelsWeb.Components;
using MyHotelsWeb.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

var builder = WebApplication.CreateBuilder(args);

// 1. Serviços: o que o contentor sabe criar
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient para a API do MyHotels: o endereço vem do AppConfig (RCLAPI).
// Só os serviços da RCLAPI o usam (pela ApiClienteBase); as páginas pedem as interfaces.
builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
{
    client.BaseAddress = new Uri(AppConfig.ApiUrl);
    client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
    // Sem resposta em 15 segundos: desiste (o cliente vê "O MyHotels está a demorar a responder").
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Os serviços de dados (RCLAPI): hotéis, alojamentos, categorias, contas e reservas.
// Falsos ou a sério, conforme AppConfig.UsarDadosFalsos (ver RCLAPI/Servicos/RegistoServicos.cs).
builder.Services.AddServicosMyHotels();

// As notificações (RCLComum). Scoped: na Web, um objeto por separador do browser.
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

// ---------- A sessão na Web ----------
// Este projeto é um SERVIDOR: os componentes correm aqui e o browser só desenha o que recebe pelo SignalR.
// Por isso é ele que fala com a API e guarda o token JWT (na memória); o browser só leva um cookie.

// O cofre das sessões: Singleton, um para o servidor inteiro.
builder.Services.AddSingleton<ArmazemSessoes>();

// A sessão de cada separador (o ApiClienteBase pede-a para juntar o token aos pedidos).
builder.Services.AddScoped<ISessaoUtilizador, SessaoWeb>();

// O cookie de sessão. Leva só o número da gaveta do cofre e os dados para o "Olá, Ana" (cifrados).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyHotels.Sessao";
        // HttpOnly: o JavaScript do browser não o consegue ler (um script malicioso não o rouba).
        options.Cookie.HttpOnly = true;
        // Secure: só viaja por https.
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // SameSite Lax: não vai em pedidos feitos por outros sites (protege contra CSRF).
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Dura o mesmo que o token da API (8 horas), sem se prolongar sozinho.
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
        options.LoginPath = "/conta/entrar";
        // O login das páginas volta com ?voltar=..., como no <IrParaEntrar />.
        options.ReturnUrlParameter = "voltar";
        // Em cada pedido HTTP: o cookie é válido, mas a gaveta ainda existe? (ver ArmazemSessoes)
        options.Events.OnValidatePrincipal = ArmazemSessoes.ValidarCookieAsync;
    });
builder.Services.AddAuthorization();

// Quem é o utilizador passa em cascata a todos os componentes:
// é o que o <AuthorizeView> do TopBar e o <AuthorizeRouteView> do Routes leem.
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// 2. Pipeline: por onde passa cada pedido HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Lê o cookie (quem és) e verifica as permissões. Antes do UseAntiforgery.
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// Sair. Um endpoint normal (não é uma página): a resposta apaga o cookie e volta à Home.
app.MapGet("/conta/sair", async (HttpContext http, ArmazemSessoes armazem) =>
{
    // 1. Tira a gaveta do cofre: o token é esquecido.
    if (http.User.FindFirst(Identidade.ClaimSessao)?.Value is string numero)
        armazem.Remover(numero);

    // 2. Apaga o cookie (só se consegue na resposta a um pedido HTTP).
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();
