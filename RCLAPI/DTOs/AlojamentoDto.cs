namespace RCLAPI.DTOs;

// Um alojamento (o "produto" do MyHotels), como chega de GET /api/Alojamentos.
// Os nomes das propriedades são os da API: o JSON tem de caber aqui, campo a campo.
public class AlojamentoDto
{
    public int Id { get; set; }

    // Traz o hotel e o alojamento juntos: "Hotel Alfa — Suite Panorâmica".
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public string? ImagemUrl { get; set; }

    // O preço de uma noite, antes e depois do desconto do modo de disponibilização.
    public decimal PrecoNoite { get; set; }
    public decimal Desconto { get; set; }
    public decimal PrecoComDesconto { get; set; }

    // Quantas unidades iguais há para reservar.
    public int Stock { get; set; }
    public bool DisponivelParaReserva { get; set; }

    // Quantas pessoas cabem em cada unidade.
    public int Capacidade { get; set; }
    public int Estrelas { get; set; }

    // As três maneiras de classificar: categoria (Hotel, Pousada...), subcategoria (Suite, T1...) e modo (Meia pensão...).
    public int CategoriaId { get; set; }
    public string Categoria { get; set; } = "";
    public int TipoAlojamentoId { get; set; }
    public string TipoAlojamento { get; set; } = "";
    public string ModoDisponibilizacao { get; set; } = "";
    public bool CancelamentoGratuito { get; set; }

    public string? Morada { get; set; }

    // ---------- Calculados aqui, não vêm da API ----------

    // A API não tem uma tabela de hotéis: o hotel é o que está antes do travessão no Nome.
    private const string Separador = " — ";
    public string Hotel => Nome.Split(Separador)[0].Trim();

    // E o nome do alojamento é o que está depois ("Suite Panorâmica").
    public string NomeCurto => Nome.Contains(Separador) ? Nome[(Nome.IndexOf(Separador) + Separador.Length)..].Trim() : Nome;

    // Quantas unidades se podem pedir de uma vez: o stock, até 20 (o limite da API).
    public int Maximo => DisponivelParaReserva ? Math.Min(Stock, 20) : 0;
    public bool PodeReservar => Maximo > 0;
}
