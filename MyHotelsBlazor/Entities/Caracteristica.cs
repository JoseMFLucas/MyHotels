using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Uma característica (Wi-Fi, Piscina, Vista mar, Ar condicionado...).
// Tabela Caracteristicas.
public class Caracteristica
{
    public int Id { get; set; }

    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Nome do ícone a mostrar no frontend (ex.: "bi-wifi").
    [StringLength(100)]
    public string? Icone { get; set; }

    // A quem se aplica: "Estabelecimento", "Alojamento" ou "Ambos".
    [StringLength(50)]
    public string? Ambito { get; set; }

    [JsonIgnore]
    public ICollection<EstabelecimentoCaracteristica>? estabelecimentos { get; set; }

    [JsonIgnore]
    public ICollection<AlojamentoCaracteristica>? alojamentos { get; set; }
}
