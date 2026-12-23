using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MyHotelsBlazor.Entities;

// Um alojamento (o que se reserva: um quarto, uma suite...). Tabela Alojamentos.
public class Alojamento
{
    public int Id { get; set; }

    [StringLength(150)]
    [Required]
    public string? Nome { get; set; }

    [StringLength(1000)]
    public string? Descricao { get; set; }

    // Área em metros quadrados.
    [Column(TypeName = "decimal(8,2)")]
    public decimal AreaM2 { get; set; }

    // Número máximo de hóspedes.
    public int LotacaoMax { get; set; }

    public int NumeroQuartos { get; set; }

    // Preço por noite. decimal para dinheiro, com 2 casas decimais.
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoNoite { get; set; }

    // Quantas unidades iguais existem (o "stock" do alojamento).
    public int Quantidade { get; set; }

    public bool Ativo { get; set; }

    public DateTime DataCriacao { get; set; }

    // Relação "possui" (obrigatória): o estabelecimento a que pertence.
    public int EstabelecimentoId { get; set; }
    public Estabelecimento estabelecimento { get; set; }

    // Relação "classifica" (obrigatória): a categoria do alojamento.
    public int CategoriaId { get; set; }
    public Categoria categoria { get; set; }

    [JsonIgnore]
    public ICollection<Disponibilidade>? disponibilidades { get; set; }

    [JsonIgnore]
    public ICollection<AlojamentoCaracteristica>? caracteristicas { get; set; }

    [JsonIgnore]
    public ICollection<Imagem>? imagens { get; set; }

    [JsonIgnore]
    public ICollection<ReservaAlojamento>? reservas { get; set; }
}
