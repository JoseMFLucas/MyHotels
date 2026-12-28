using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoAlojamentos.Entities
{
    /// <summary>Meios de pagamento simulados (regra de negócio RN-20).</summary>
    public enum MetodoPagamento
    {
        CartaoCredito = 1,
        MbWay = 2,
        TransferenciaBancaria = 3,
        DinheiroNaRececao = 4
    }

    /// <summary>
    /// Recibo / documento de reserva emitido para uma reserva paga.
    /// Relação 1-para-1 com Reserva (uma reserva tem no máximo um recibo).
    /// Os valores são um snapshot: o recibo não muda se o preço do alojamento mudar.
    /// </summary>
    public class Recibo
    {
        [Key]
        public int Id { get; set; }

        /// <summary>Número do documento, ex.: REC-2026-000123.</summary>
        [Required]
        [StringLength(20)]
        [Display(Name = "Número do Recibo")]
        public string NumeroRecibo { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Reserva")]
        public int ReservaId { get; set; }
        public Reserva? Reserva { get; set; }

        [Display(Name = "Data de emissão")]
        public DateTime DataEmissao { get; set; } = DateTime.Now;

        [Display(Name = "Data do pagamento")]
        public DateTime? DataPagamento { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Nome do cliente")]
        public string NomeCliente { get; set; } = string.Empty;

        [StringLength(9)]
        [Display(Name = "NIF")]
        public string? NIF { get; set; }

        /// <summary>Morada de faturação copiada para o documento (snapshot).</summary>
        [StringLength(300)]
        [Display(Name = "Morada de faturação")]
        public string? MoradaFaturacao { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal (€)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "IVA (%)")]
        public decimal TaxaIVA { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "IVA (€)")]
        public decimal ValorIVA { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total (€)")]
        public decimal Total { get; set; }

        [Display(Name = "Método de pagamento")]
        public MetodoPagamento MetodoPagamento { get; set; } = MetodoPagamento.CartaoCredito;

        [StringLength(50)]
        [Display(Name = "Referência do pagamento")]
        public string? ReferenciaPagamento { get; set; }

        [Display(Name = "Pago")]
        public bool Pago { get; set; } = false;

        /// <summary>Documento já expedido ao cliente (simulação de expedição).</summary>
        [Display(Name = "Documento expedido")]
        public bool Expedido { get; set; } = false;
    }
}
