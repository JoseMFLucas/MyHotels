using System.ComponentModel.DataAnnotations;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Modo de disponibilização: como o alojamento é posto à venda.
    /// Ex.: "Alojamento completo", "Quarto com pequeno-almoço", "Só quarto",
    /// "Reserva flexível (cancelamento gratuito)". Muitos alojamentos usam o mesmo modo.
    /// </summary>
    public class ModoDisponibilizacao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do modo é obrigatório.")]
        [StringLength(60, MinimumLength = 3,
            ErrorMessage = "O nome do modo deve ter entre 3 e 60 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [Range(0, 100, ErrorMessage = "O desconto tem de estar entre 0 e 100 (%).")]
        [Display(Name = "Desconto (%)")]
        public decimal Desconto { get; set; } = 0;

        [Display(Name = "Cancelamento gratuito")]
        public bool CancelamentoGratuito { get; set; } = false;

        public ICollection<Alojamento> Alojamentos { get; set; } = new List<Alojamento>();
    }
}
