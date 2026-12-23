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

    // Ainda não há API? true = as páginas usam os dados inventados (Servicos/Falsos/DadosFalsos.cs).
    // Quando a API estiver pronta: false, e as mesmas páginas passam a pedir os dados à API.
    // (static readonly e não const: assim o compilador não avisa "código inalcançável" no RegistoServicos.)
    public static readonly bool UsarDadosFalsos = true;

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
