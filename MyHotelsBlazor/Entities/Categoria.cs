using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Uma categoria de alojamento (ex.: "Quarto", "Suite", "Apartamento").
// A relação "agrupa" é com a própria tabela: uma categoria pode ter uma categoria-pai,
// e assim fazem-se as subcategorias (ex.: Quarto > Quarto Duplo). Tabela Categorias.
public class Categoria
{
    public int Id { get; set; }

    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    [StringLength(500)]
    public string? Descricao { get; set; }

    // Posição nas listagens.
    public int Ordem { get; set; }

    public bool Ativa { get; set; }

    // Relação "agrupa" (opcional): a categoria-pai. int? porque as categorias de topo não têm pai.
    public int? CategoriaPaiId { get; set; }
    public Categoria? categoriaPai { get; set; }

    [JsonIgnore]
    public ICollection<Categoria>? subcategorias { get; set; }

    [JsonIgnore]
    public ICollection<Alojamento>? alojamentos { get; set; }

    [JsonIgnore]
    public ICollection<Imagem>? imagens { get; set; }
}
