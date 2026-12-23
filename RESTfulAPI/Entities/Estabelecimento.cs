using RCLAPI.DTOs;

namespace RESTfulAPI.Entities
{
    public class Estabelecimento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";

        // "Hotel" ou "Aparthotel".
        public string Tipo { get; set; } = "";

        // 1 a 5.
        public int Estrelas { get; set; }

        public string Descricao { get; set; } = "";

        // A cidade vem da Morada → Cidade do MER, já com o nome.
        public Morada morada { get; set; } = null;

        // A imagem principal: no JSON vem em Base64; o .NET converte-a sozinho para byte[].
        public byte[]? Imagem { get; set; }
    }
}
