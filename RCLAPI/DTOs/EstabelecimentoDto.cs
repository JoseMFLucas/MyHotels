namespace RCLAPI.DTOs;

// Um hotel ou aparthotel (a entidade Estabelecimento do vosso MER),
// como vai chegar de GET /api/estabelecimentos.
// Só tem o que o cliente precisa de ver: nada de dados internos da gestão.
public class EstabelecimentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // "Hotel" ou "Aparthotel".
    public string Tipo { get; set; } = "";

    // 1 a 5.
    public int Estrelas { get; set; }

    public string Descricao { get; set; } = "";

    // A cidade vem da Morada → Cidade do MER, já com o nome.
    public string Cidade { get; set; } = "";

    // A imagem principal: no JSON vem em Base64; o .NET converte-a sozinho para byte[].
    public byte[]? Imagem { get; set; }
}
