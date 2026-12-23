using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MyHotelsBlazor.Data;

namespace MyHotelsBlazor.Entities;

// Relação "reside" (N:M entre Utilizador e Morada), com atributos próprios.
// Como a relação tem atributos (Designacao, Tipo, Principal), passa a ser uma tabela.
// A chave primária é composta pelas duas chaves estrangeiras. Tabela UtilizadoresMoradas.
[PrimaryKey(nameof(UtilizadorId), nameof(MoradaId))]
public class UtilizadorMorada
{
    public string UtilizadorId { get; set; } = "";
    public ApplicationUser utilizador { get; set; }

    public int MoradaId { get; set; }
    public Morada morada { get; set; }

    // Ex.: "Casa", "Trabalho".
    [StringLength(100)]
    public string? Designacao { get; set; }

    // Ex.: "Faturação", "Residência".
    [StringLength(50)]
    public string? Tipo { get; set; }

    // É a morada principal do utilizador?
    public bool Principal { get; set; }
}
