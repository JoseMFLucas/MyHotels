using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Um estabelecimento (hotel, hostel, aldeamento...). Tabela Estabelecimentos.
public class Estabelecimento
{
    public int Id { get; set; }

    [StringLength(150)]
    [Required]
    public string? Nome { get; set; }

    [StringLength(1000)]
    public string? Descricao { get; set; }

    // Ex.: "Hotel", "Hostel", "Resort".
    [StringLength(50)]
    public string? Tipo { get; set; }

    // Número de estrelas (0 a 5).
    [Range(0, 5)]
    public int Estrelas { get; set; }

    [StringLength(256)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Telefone { get; set; }

    // Horas de check-in e check-out (time na base de dados).
    public TimeOnly HoraCheckIn { get; set; }
    public TimeOnly HoraCheckOut { get; set; }

    public bool Ativo { get; set; }

    // Relação "localiza" (obrigatória): cada estabelecimento fica numa morada.
    public int MoradaId { get; set; }
    public Morada morada { get; set; }

    // Relação "possui": um estabelecimento tem N alojamentos.
    [JsonIgnore]
    public ICollection<Alojamento>? alojamentos { get; set; }

    [JsonIgnore]
    public ICollection<EstabelecimentoCaracteristica>? caracteristicas { get; set; }

    [JsonIgnore]
    public ICollection<Imagem>? imagens { get; set; }

    [JsonIgnore]
    public ICollection<Favorito>? favoritos { get; set; }
}
