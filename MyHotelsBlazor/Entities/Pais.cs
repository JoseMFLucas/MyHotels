using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Um país (por exemplo, "Portugal"). Tabela Paises.
public class Pais
{
    public int Id { get; set; }

    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Código ISO de 2 letras (PT, ES, FR...).
    [StringLength(2)]
    public string? CodigoISO { get; set; }

    // Relação "pertence": um país tem N cidades.
    [JsonIgnore]
    public ICollection<Cidade>? cidades { get; set; }
}
