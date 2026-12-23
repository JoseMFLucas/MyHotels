using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyHotelsBlazor.Entities;

// A fatura de um pagamento (relação 1:1). Guarda uma cópia dos dados do cliente
// no momento da emissão, como numa fatura real. Tabela Faturas.
[Index(nameof(Numero), IsUnique = true)]
[Index(nameof(PagamentoId), IsUnique = true)]
public class Fatura
{
    public int Id { get; set; }

    // Ex.: "FT 2026/123".
    [StringLength(30)]
    [Required]
    public string? Numero { get; set; }

    public DateTime DataEmissao { get; set; }
    public DateTime? DataEnvio { get; set; }

    [StringLength(150)]
    [Required]
    public string? NomeCliente { get; set; }

    [StringLength(9)]
    public string? NIFCliente { get; set; }

    [StringLength(300)]
    public string? MoradaFaturacao { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ValorBase { get; set; }

    // Percentagem de IVA (ex.: 6.00).
    [Column(TypeName = "decimal(5,2)")]
    public decimal TaxaIVA { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ValorIVA { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    // Chave estrangeira para o pagamento (único: um pagamento tem no máximo uma fatura).
    public int PagamentoId { get; set; }
    public Pagamento pagamento { get; set; }
}
