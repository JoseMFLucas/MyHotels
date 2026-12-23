using System.ComponentModel.DataAnnotations;

namespace MyHotelsBlazor.Entities;

// Uma imagem. A relação "ilustra" liga-a a um utilizador, estabelecimento,
// alojamento ou categoria. Por isso as quatro chaves estrangeiras são opcionais (?):
// cada imagem preenche só a que lhe interessa. Tabela Imagens.
public class Imagem
{
    public int Id { get; set; }

    // Caminho ou nome do ficheiro (ex.: "img/hotel1.jpg").
    [StringLength(300)]
    [Required]
    public string? Url { get; set; }

    // Texto para leitores de ecrã (acessibilidade).
    [StringLength(200)]
    public string? TextoAlternativo { get; set; }

    // É a imagem principal (a capa)?
    public bool Principal { get; set; }

    public int Ordem { get; set; }

    public string? UtilizadorId { get; set; }
    public Data.ApplicationUser? utilizador { get; set; }

    public int? EstabelecimentoId { get; set; }
    public Estabelecimento? estabelecimento { get; set; }

    public int? AlojamentoId { get; set; }
    public Alojamento? alojamento { get; set; }

    public int? CategoriaId { get; set; }
    public Categoria? categoria { get; set; }
}
