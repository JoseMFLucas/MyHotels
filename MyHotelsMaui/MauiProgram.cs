using Microsoft.Extensions.Logging;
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

            // Os mesmos serviços da Web: hotéis, alojamentos, categorias (falsos ou a sério) e notificações.
            builder.Services.AddServicosMyHotels();
            builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
