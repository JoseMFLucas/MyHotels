using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Uma morada. Usada pelos estabelecimentos (localiza) e pelos utilizadores (reside).
// Tabela Moradas.
public class Morada
{
    public int Id { get; set; }

    [StringLength(200)]
    [Required]
    public string? Rua { get; set; }

    [StringLength(20)]
    public string? Numero { get; set; }

    [StringLength(100)]
    public string? Complemento { get; set; }

    [StringLength(20)]
    [Required]
    public string? CodigoPostal { get; set; }

    // Relação "fica" (obrigatória): cada morada fica numa cidade.
    public int CidadeId { get; set; }
    public Cidade cidade { get; set; }

    [JsonIgnore]
    public ICollection<Estabelecimento>? estabelecimentos { get; set; }

    [JsonIgnore]
    public ICollection<UtilizadorMorada>? residentes { get; set; }
}
