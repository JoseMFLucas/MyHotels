using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs
{
    /// <summary>
    /// Alojamento tal como o frontend o mostra: já com os nomes das chaves
    /// estrangeiras resolvidos (nunca com ids soltos) e com a morada completa.
    /// </summary>
    public class AlojamentoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal PrecoNoite { get; set; }
        public int Stock { get; set; }
        public int Estrelas { get; set; }
        public string? ImagemUrl { get; set; }
        public bool Ativo { get; set; }
        public bool Visivel { get; set; }
        public bool DisponivelParaReserva { get; set; }
        public bool EmDestaque { get; set; }

        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;

        public int TipoAlojamentoId { get; set; }
        public string TipoAlojamento { get; set; } = string.Empty;
        public int Capacidade { get; set; }

        public int ModoDisponibilizacaoId { get; set; }
        public string ModoDisponibilizacao { get; set; } = string.Empty;
        public decimal Desconto { get; set; }
        public bool CancelamentoGratuito { get; set; }

        public int MoradaId { get; set; }
        public string? Morada { get; set; }

        /// <summary>Preço final para o cliente, já com o desconto do modo.</summary>
        public decimal PrecoComDesconto { get; set; }

        /// <summary>Quantidade que o carrinho tem de pedir para ser válida.</summary>
        public int PedidoMinimo => 1;
    }

    /// <summary>Criação/alteração de um alojamento (uso exclusivo de Admin/Funcionário).</summary>
    public class AlojamentoCreateDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(120, MinimumLength = 5)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Descricao { get; set; }

        [Range(10, 5000, ErrorMessage = "O preço por noite tem de estar entre 10 e 5000 €.")]
        public decimal PrecoNoite { get; set; }

        [Range(0, 999)]
        public int Stock { get; set; }

        [Range(0, 5)]
        public int Estrelas { get; set; } = 3;

        public string? ImagemUrl { get; set; }
        public bool Ativo { get; set; } = true;
        public bool Visivel { get; set; } = true;
        public bool DisponivelParaReserva { get; set; } = true;
        public bool EmDestaque { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
        public int CategoriaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Escolha um tipo de alojamento.")]
        public int TipoAlojamentoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Escolha um modo de disponibilização.")]
        public int ModoDisponibilizacaoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Escolha uma morada.")]
        public int MoradaId { get; set; }
    }
}
