using System.ComponentModel.DataAnnotations;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Tipo / tipologia de alojamento: Quarto Duplo, Suite, Apartamento T2, etc.
    /// É a segunda forma de categorizar (sub-categoria), usada no segundo friso.
    /// </summary>
    public class TipoAlojamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do tipo é obrigatório.")]
        [StringLength(60, MinimumLength = 3,
            ErrorMessage = "O nome do tipo deve ter entre 3 e 60 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [Range(1, 12, ErrorMessage = "A capacidade tem de estar entre 1 e 12 pessoas.")]
        [Display(Name = "Capacidade (pessoas)")]
        public int Capacidade { get; set; } = 2;

        [Range(0, 5, ErrorMessage = "As estrelas têm de estar entre 0 e 5.")]
        [Display(Name = "Estrelas")]
        public int Estrelas { get; set; } = 3;

        public ICollection<Alojamento> Alojamentos { get; set; } = new List<Alojamento>();
    }
}
