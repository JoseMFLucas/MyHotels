using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RCLAPI;

// A configuração do frontend MyHotels, num só sítio.
public static class AppConfig
{
    // false = localhost (Web e Windows). true = Dev Tunnel (também Android)
    public const bool UsarTunel = false;

    // Porta https da API (mudar quando a API existir)
    public const string ApiUrlLocal = "https://localhost:7123/";

    // URL do Dev Tunnel, sem /swagger e com / no fim
    public const string ApiUrlTunel = "https://abcd1234-7123.uks1.devtunnels.ms/";

    // O endereço que as apps usam
    public static string ApiUrl => UsarTunel ? ApiUrlTunel : ApiUrlLocal;

    // Nome do HttpClient que fala com a API
    public const string ApiClientName = "MyHotelsAPI";

    // Header que salta a página de aviso do Dev Tunnel
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";
}
