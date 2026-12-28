using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyHotelsMaui.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

namespace MyHotelsMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // HttpClient para a API do MyHotels: o endereço vem do AppConfig (RCLAPI)
            builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
            {
                client.BaseAddress = new Uri(AppConfig.ApiUrl);
                client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
                client.Timeout = TimeSpan.FromSeconds(15);
            });

            // Os mesmos serviços da Web: hotéis, alojamentos, contas, reservas (falsos ou a sério) e notificações.
            builder.Services.AddServicosMyHotels();
            builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

            // ---------- A sessão no MAUI ----------
            // Aqui não há servidor nem cookies: a app fala diretamente com a API e guarda o token
            // no SecureStorage do telemóvel ou do PC.
            // Um só objeto, pedido por dois nomes: a página Entrar pede SessaoMaui (para o EntrarAsync);
            // o ApiClienteBase e o TopBar pedem ISessaoUtilizador. As duas linhas dão o MESMO objeto.
            builder.Services.AddScoped<SessaoMaui>();
            builder.Services.AddScoped<ISessaoUtilizador>(servicos => servicos.GetRequiredService<SessaoMaui>());

            // Quem é o utilizador, para o <AuthorizeView> (na Web, o ASP.NET Core já traz um).
            builder.Services.AddScoped<AuthenticationStateProvider, EstadoAutenticacaoMaui>();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
