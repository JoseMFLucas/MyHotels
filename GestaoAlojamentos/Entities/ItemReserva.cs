using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Uma linha de uma reserva: um alojamento e quantas unidades dele.
    /// É a tabela que liga Reservas e Alojamentos (relação N-para-N com dados).
    /// Ex.: a reserva MH-2026-000123 tem 2 × Quarto Duplo e 1 × Suite.
    /// </summary>
    public class ItemReserva
    {
        [Key]
        public int Id { get; set; }

        public int ReservaId { get; set; }
        public Reserva? Reserva { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Escolha um alojamento.")]
        [Display(Name = "Alojamento")]
        public int AlojamentoId { get; set; }
        public Alojamento? Alojamento { get; set; }

        [Range(1, 20, ErrorMessage = "O número de unidades tem de estar entre 1 e 20.")]
        [Display(Name = "Unidades")]
        public int Quantidade { get; set; } = 1;

        /// <summary>Preço por noite no momento da reserva (snapshot do preço).</summary>
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Preço / noite (€)")]
        public decimal PrecoNoite { get; set; }

        /// <summary>Desconto aplicado pelo modo de disponibilização (snapshot, em %).</summary>
        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Desconto (%)")]
        public decimal Desconto { get; set; }

        /// <summary>Preço × noites × unidades, já com desconto e com IVA incluído.</summary>
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total (€)")]
        public decimal Total { get; set; }
    }
}
