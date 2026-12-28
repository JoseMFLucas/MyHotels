using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoAlojamentos.Entities
{
    /// <summary>
    /// Alojamento posto à reserva (o "produto" do enunciado: quarto ou apartamento).
    /// As três formas de categorização pedidas pelo enunciado são:
    ///   Categoria (ex.: Hotel / Aparthotel)  -> 1.º friso
    ///   TipoAlojamento (Quarto Duplo, Suite) -> 2.º friso (sub-categoria)
    ///   ModoDisponibilizacao (como é vendido) -> filtro no catálogo
    /// A Ativo/Visivel controla se aparece ao cliente na aplicação MyHotels.
    /// </summary>
    public class Alojamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do alojamento é obrigatório.")]
        [StringLength(120, MinimumLength = 5,
            ErrorMessage = "O nome do alojamento deve ter entre 5 e 120 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Descrição")]
        [DataType(DataType.MultilineText)]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O preço por noite é obrigatório.")]
        [Range(10, 5000, ErrorMessage = "O preço por noite tem de estar entre 10 e 5000 €.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Preço / noite (€)")]
        [DataType(DataType.Currency)]
        public decimal PrecoNoite { get; set; }

        /// <summary>Stock: quantas unidades deste alojamento existem para reserva.</summary>
        [Range(0, 999, ErrorMessage = "O stock tem de estar entre 0 e 999.")]
        [Display(Name = "Stock disponível")]
        public int Stock { get; set; } = 0;

        /// <summary>Estrelas do alojamento em concreto (pode diferir do tipo).</summary>
        [Range(0, 5, ErrorMessage = "As estrelas têm de estar entre 0 e 5.")]
        [Display(Name = "Estrelas")]
        public int Estrelas { get; set; } = 3;

        [Display(Name = "Imagem (ficheiro)")]
        public string? ImagemUrl { get; set; }

        /// <summary>Ativo/inativo: um alojamento inativo nunca aparece ao cliente.</summary>
        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        /// <summary>Visível/invisível: retira-o do catálogo sem o desativar.</summary>
        [Display(Name = "Visível para os clientes")]
        public bool Visivel { get; set; } = true;

        [Display(Name = "Disponível para reserva")]
        public bool DisponivelParaReserva { get; set; } = true;

        [Display(Name = "Em destaque")]
        public bool EmDestaque { get; set; } = false;

        // ----- Chaves estrangeiras -----

        [Required(ErrorMessage = "Escolha uma categoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        [Required(ErrorMessage = "Escolha um tipo de alojamento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Escolha um tipo de alojamento.")]
        [Display(Name = "Tipo de Alojamento")]
        public int TipoAlojamentoId { get; set; }
        public TipoAlojamento? TipoAlojamento { get; set; }

        [Required(ErrorMessage = "Escolha um modo de disponibilização.")]
        [Range(1, int.MaxValue, ErrorMessage = "Escolha um modo de disponibilização.")]
        [Display(Name = "Modo de Disponibilização")]
        public int ModoDisponibilizacaoId { get; set; }
        public ModoDisponibilizacao? ModoDisponibilizacao { get; set; }

        /// <summary>
        /// Morada física. Relação 1-para-1: a FK fica desta lado e é UNIQUE
        /// (configurado no ApplicationDbContext), para que a mesma morada
        /// não seja partilhada por dois alojamentos.
        /// </summary>
        [Required(ErrorMessage = "Escolha a morada do alojamento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Escolha a morada do alojamento.")]
        [Display(Name = "Morada")]
        public int MoradaId { get; set; }
        public Morada? Morada { get; set; }

        // ----- Navegação -----

        public ICollection<ItemReserva> ItensReserva { get; set; } = new List<ItemReserva>();

        /// <summary>
        /// O hotel é o que está antes do travessão no nome:
        /// "Hotel Alfa — Suite Panorâmica" pertence ao "Hotel Alfa".
        /// É assim que se garante que uma reserva é só de um hotel.
        /// </summary>
        [NotMapped]
        public string Hotel => Nome.Split(" — ")[0].Trim();
    }
}
