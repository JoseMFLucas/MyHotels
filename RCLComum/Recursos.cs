using RCLAPI;

namespace RCLComum;

// Os caminhos de todas as imagens do MyHotels, num só sítio.
// As imagens estão em RCLComum/wwwroot/images; as apps veem-nas em "_content/RCLComum/images/...".
// Nenhum componente escreve um caminho à mão: usa Recursos.Icones.Info, Recursos.SemImagem, ...
// Mudar um ficheiro de sítio é mudar uma linha aqui, e muda na Web, no Windows e no Android.
public static class Recursos
{
    // const: o valor fica fixo quando o programa é compilado.
    private const string Pasta = "_content/RCLComum/images/";

    // A imagem que aparece quando um hotel ou um alojamento não tem imagem.
    public const string SemImagem = Pasta + "sem-imagem.svg";

    // O endereço completo de uma imagem de um alojamento.
    // A API manda um caminho curto ("img/alojamento-01.svg"); o ficheiro está na app de gestão.
    // Os que começam por _content (os de demonstração) vêm com a própria app: ficam como estão.
    public static string Imagem(string? url) =>
        string.IsNullOrWhiteSpace(url) ? SemImagem
        : url.StartsWith("_content/") || url.StartsWith("http") ? url
        : AppConfig.ImagensUrl + url.TrimStart('/');

    // As imagens da marca.
    public static class Marca
    {
        public const string Logotipo = Pasta + "marca/logotipo.svg";
        public const string Banner = Pasta + "marca/myhotels.jpg";
    }

    // Os ícones (ficheiros .svg na pasta images/icons).
    // O componente <Icone Nome="info" /> usa o método Caminho; as constantes servem
    // para quem precisar do caminho noutro sítio (por exemplo, num <img>).
    public static class Icones
    {
        public const string Carrinho = Pasta + "icons/carrinho.svg";
        public const string Coracao = Pasta + "icons/coracao.svg";
        public const string CoracaoCheio = Pasta + "icons/coracao-cheio.svg";
        public const string Localizacao = Pasta + "icons/localizacao.svg";
        public const string Lupa = Pasta + "icons/lupa.svg";
        public const string Info = Pasta + "icons/info.svg";

        // "info" → "_content/RCLComum/images/icons/info.svg"
        public static string Caminho(string nome) => $"{Pasta}icons/{nome}.svg";
    }
}
