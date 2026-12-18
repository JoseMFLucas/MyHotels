using MyHotelsWeb.Components;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;
var teste;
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

// Os serviços de dados (RCLAPI): hotéis, alojamentos e categorias.
// Falsos ou a sério, conforme AppConfig.UsarDadosFalsos (ver RCLAPI/Servicos/RegistoServicos.cs).
builder.Services.AddServicosMyHotels();

// As notificações (RCLComum). Scoped: na Web, um objeto por separador do browser.
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

var app = builder.Build();

// 2. Pipeline: por onde passa cada pedido HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();
