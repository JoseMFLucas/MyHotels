using System.ComponentModel.DataAnnotations;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Categoria de alojamento (ex.: Hotel, Aparthotel, Pousada, Hostel).
    /// Um alojamento pertence a uma e uma só categoria.
    /// </summary>
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [StringLength(60, MinimumLength = 3,
            ErrorMessage = "O nome da categoria deve ter entre 3 e 60 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300,
            ErrorMessage = "A descrição não pode exceder 300 caracteres.")]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [Display(Name = "Ícone (imagem)")]
        public string? ImagemUrl { get; set; }

        /// <summary>Uma categoria inativa, e os alojamentos dela, não aparecem ao cliente.</summary>
        [Display(Name = "Ativa")]
        public bool Ativo { get; set; } = true;

        // Relação: uma Categoria tem muitos Alojamentos.
        public ICollection<Alojamento> Alojamentos { get; set; } = new List<Alojamento>();
    }
}
