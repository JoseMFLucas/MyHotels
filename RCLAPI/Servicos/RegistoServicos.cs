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
            services.AddScoped<IEstabelecimentosApi, EstabelecimentosFalsos>();
            services.AddScoped<IAlojamentosApi, AlojamentosFalsos>();
            services.AddScoped<ICategoriasApi, CategoriasFalsas>();
        }
        else
        {
            // Com API: a página pede IAlojamentosApi e recebe AlojamentosApi (HTTP).
            services.AddScoped<IEstabelecimentosApi, EstabelecimentosApi>();
            services.AddScoped<IAlojamentosApi, AlojamentosApi>();
            services.AddScoped<ICategoriasApi, CategoriasApi>();
        }

        return services;
    }
}
