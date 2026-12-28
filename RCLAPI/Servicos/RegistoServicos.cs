using Microsoft.Extensions.DependencyInjection;
using RCLAPI.Servicos.Falsos;

namespace RCLAPI.Servicos;

// Regista, de uma vez, os serviços da API nas duas apps (Program.cs e MauiProgram.cs).
// Assim a escolha "dados falsos ou API a sério" fica num só sítio (AppConfig.UsarDadosFalsos),
// e as duas apps chamam só builder.Services.AddServicosMyHotels().
// "this IServiceCollection": é um método de extensão, parece um método do próprio Services.
public static class RegistoServicos
{
    public static IServiceCollection AddServicosMyHotels(this IServiceCollection services)
    {
        if (AppConfig.UsarDadosFalsos)
        {
            // Sem API: a página pede IAlojamentosApi e recebe AlojamentosFalsos.
            services.AddScoped<IAlojamentosApi, AlojamentosFalsos>();
            services.AddScoped<ICategoriasApi, CategoriasFalsas>();
            services.AddScoped<IAutenticacaoApi, AutenticacaoFalsa>();
            services.AddScoped<IReservasApi, ReservasFalsas>();
        }
        else
        {
            // Com API: a página pede IAlojamentosApi e recebe AlojamentosApi (HTTP).
            services.AddScoped<IAlojamentosApi, AlojamentosApi>();
            services.AddScoped<ICategoriasApi, CategoriasApi>();
            services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
            services.AddScoped<IReservasApi, ReservasApi>();
        }

        // Isto fica sempre no dispositivo, com ou sem API: os favoritos e a reserva em preparação.
        // Scoped: na Web, um objeto por separador do browser; no MAUI, um para a app inteira.
        services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
        services.AddScoped<IFavoritosEstado, FavoritosLocais>();
        services.AddScoped<IReservaEstado, ReservaLocal>();

        return services;
    }
}
