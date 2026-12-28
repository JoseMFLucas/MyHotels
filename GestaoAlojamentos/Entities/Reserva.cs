using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestaoAlojamentos.Data;                  // ApplicationUser


namespace GestaoAlojamentos.Entities
{
    /// <summary>Estados possíveis de uma reserva (regra de negócio RN-14 a RN-17).</summary>
    public enum EstadoReserva
    {
        Pendente = 1,      // criada pelo cliente, à espera de decisão
        Confirmada = 2,    // confirmada pelo Funcionário/Admin
        Rejeitada = 3,     // rejeitada pelo Funcionário/Admin
        Paga = 4,          // pagamento simulado registado
        Cancelada = 5,     // cancelada pelo cliente ou pela empresa
        Concluida = 6      // estadia terminou
    }

    /// <summary>
    /// Reserva efetuada na aplicação MyHotels.
    /// Uma reserva tem um ou mais alojamentos (os Itens), com as quantidades,
    /// mas todos do mesmo hotel, conforme o ponto 7 do enunciado.
    /// </summary>
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        /// <summary>Referência legível mostrada ao cliente, ex.: MH-2026-000123.</summary>
        [Required]
        [StringLength(20)]
        [Display(Name = "Referência")]
        public string Referencia { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Cliente")]
        public string ClienteId { get; set; } = string.Empty;
        public ApplicationUser? Cliente { get; set; }

        /// <summary>Os alojamentos reservados (relação 1-para-N).</summary>
        public ICollection<ItemReserva> Itens { get; set; } = new List<ItemReserva>();

        [Required(ErrorMessage = "A data de entrada é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-in")]
        public DateTime DataEntrada { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "A data de saída é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-out")]
        public DateTime DataSaida { get; set; } = DateTime.Today.AddDays(2);

        [Range(1, 200, ErrorMessage = "O número de hóspedes tem de estar entre 1 e 200.")]
        [Display(Name = "Hóspedes")]
        public int NumeroHospedes { get; set; } = 2;

        /// <summary>Soma dos itens, já com desconto e sem IVA.</summary>
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal (€)")]
        public decimal Subtotal { get; set; }

        /// <summary>Taxa de IVA aplicada (6 % / 13 % / 23 % em Portugal).</summary>
        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "IVA (%)")]
        public decimal TaxaIVA { get; set; } = 6m;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "IVA (€)")]
        public decimal ValorIVA { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total a pagar (€)")]
        public decimal Total { get; set; }

        [Display(Name = "Estado")]
        public EstadoReserva Estado { get; set; } = EstadoReserva.Pendente;

        [Display(Name = "Data da reserva")]
        public DateTime DataReserva { get; set; } = DateTime.Now;

        [StringLength(300)]
        [Display(Name = "Observações")]
        public string? Observacoes { get; set; }

        /// <summary>O recibo emitido para esta reserva (relação 1-para-1).</summary>
        public Recibo? Recibo { get; set; }

        /// <summary>Número de noites da reserva (propriedade calculada, não vai à BD).</summary>
        [NotMapped]
        public int Noites => Math.Max(1, (DataSaida - DataEntrada).Days);

        /// <summary>Paga e com o dia de saída já chegado: pode ser dada por concluída.</summary>
        [NotMapped]
        public bool PodeConcluir => Estado == EstadoReserva.Paga && DataSaida.Date <= DateTime.Today;
    }
}
