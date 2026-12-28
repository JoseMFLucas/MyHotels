namespace RCLAPI;

// A configuração do frontend MyHotels, num só sítio. As duas apps (Web e MAUI) leem daqui.
public static class AppConfig
{
    // true  = a app funciona sozinha, com dados inventados (Servicos/Falsos). Não precisa da API.
    // false = as mesmas páginas passam a pedir tudo à API. É a única linha a mudar para ligar as duas partes.
    // (static readonly e não const: assim o compilador não avisa "código inalcançável" no RegistoServicos.)
    public static readonly bool UsarDadosFalsos = false;

    // false = localhost (Web e Windows). true = Dev Tunnel (também Android).
    public const bool UsarTunel = false;

    // A porta https da API (a do launchSettings.json da RESTfulAPI).
    public const string ApiUrlLocal = "https://localhost:7120/";

    // URL do Dev Tunnel da API, sem /swagger e com / no fim. Cada túnel tem o seu: pôr aqui o verdadeiro.
    public const string ApiUrlTunel = "https://abcd1234-7120.uks1.devtunnels.ms/";

    // As fotografias estão na app de gestão (é lá que se carregam), por isso têm outro endereço.
    public const string ImagensUrlLocal = "https://localhost:7222/";
    public const string ImagensUrlTunel = "https://abcd1234-7222.uks1.devtunnels.ms/";

    // Os endereços que as apps usam (não mexer: mudam com o UsarTunel).
    public static string ApiUrl => UsarTunel ? ApiUrlTunel : ApiUrlLocal;
    public static string ImagensUrl => UsarTunel ? ImagensUrlTunel : ImagensUrlLocal;

    // Nome do HttpClient que fala com a API
    public const string ApiClientName = "MyHotelsAPI";

    // Header que salta a página de aviso do Dev Tunnel
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";
}
