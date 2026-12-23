using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Uma cidade. Tabela Cidades.
public class Cidade
{
    public int Id { get; set; }

    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Relação "pertence" (obrigatória): cada cidade pertence a um país.
    public int PaisId { get; set; }
    public Pais pais { get; set; }

    // Relação "fica": numa cidade ficam N moradas.
    [JsonIgnore]
    public ICollection<Morada>? moradas { get; set; }
}
