using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs
{
    /// <summary>O que a API devolve ao cliente sobre uma categoria.</summary>
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? ImagemUrl { get; set; }
        public int TotalAlojamentos { get; set; }
    }

    /// <summary>O que o cliente envia para criar/alterar uma categoria.</summary>
    public class CategoriaCreateDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(60, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        public string? ImagemUrl { get; set; }
    }
}
