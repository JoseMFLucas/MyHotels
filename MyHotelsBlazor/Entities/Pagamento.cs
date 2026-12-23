using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotelsBlazor.Entities;

// Um pagamento (simulado) de uma reserva. Tabela Pagamentos.
public class Pagamento
{
    public int Id { get; set; }

    // "MBWay", "Multibanco", "Cartao"...
    [StringLength(30)]
    [Required]
    public string? Metodo { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Valor { get; set; }

    // "Pendente", "Pago", "Falhado", "Reembolsado".
    [StringLength(30)]
    [Required]
    public string? Estado { get; set; }

    [StringLength(50)]
    public string? Referencia { get; set; }

    public DateTime DataCriacao { get; set; }

    // Fica vazio até o pagamento ser feito.
    public DateTime? DataPagamento { get; set; }

    // Relação "gera" (obrigatória): a reserva paga.
    public int ReservaId { get; set; }
    public Reserva reserva { get; set; }

    // Relação "gera" com Fatura (1:1): a fatura emitida para este pagamento.
    public Fatura? fatura { get; set; }
}
