using System.ComponentModel.DataAnnotations;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Morada em tabela própria.
    /// Usada em dois pontos do modelo:
    ///   1) morada física do alojamento (relação 1-para-1 com Alojamento);
    ///   2) morada de faturação do Cliente (relação 1-para-muitos com ApplicationUser).
    /// Conforme o "extra" da ficha 5, uma morada que não esteja a ser usada
    /// por ninguém pode ser apagada sem deixar lixo na base de dados.
    /// </summary>
    public class Morada
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A rua é obrigatória.")]
        [StringLength(150)]
        [Display(Name = "Rua")]
        public string Rua { get; set; } = string.Empty;

        [Required(ErrorMessage = "O número é obrigatório.")]
        [StringLength(20)]
        [Display(Name = "Número")]
        public string Numero { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Andar / Fração")]
        public string? Andar { get; set; }

        [Required(ErrorMessage = "O código postal é obrigatório.")]
        [StringLength(8, MinimumLength = 4,
            ErrorMessage = "O código postal tem de ter entre 4 e 8 caracteres.")]
        [Display(Name = "Código Postal")]
        public string CodigoPostal { get; set; } = string.Empty;

        [Required(ErrorMessage = "A localidade é obrigatória.")]
        [StringLength(60)]
        [Display(Name = "Localidade")]
        public string Localidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "O país é obrigatório.")]
        [StringLength(60)]
        [Display(Name = "País")]
        public string Pais { get; set; } = "Portugal";

        // Navegação inversa: o alojamento que fica nesta morada (se algum).
        public Alojamento? Alojamento { get; set; }

        // Texto pronto a mostrar no ecrã.
        public string EnderecoCompleto =>
            string.IsNullOrWhiteSpace(Andar)
                ? $"{Rua}, {Numero} — {CodigoPostal} {Localidade}, {Pais}"
                : $"{Rua}, {Numero}, {Andar} — {CodigoPostal} {Localidade}, {Pais}";
    }
}
