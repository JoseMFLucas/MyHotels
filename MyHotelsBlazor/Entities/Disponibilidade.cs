using System.ComponentModel.DataAnnotations;

namespace MyHotelsBlazor.Entities;

// Quantas unidades de um alojamento estão disponíveis entre duas datas.
// Tabela Disponibilidades.
public class Disponibilidade
{
    public int Id { get; set; }

    public DateOnly DataInicio { get; set; }
    public DateOnly DataFim { get; set; }

    public int Quantidade { get; set; }

    [StringLength(500)]
    public string? Observacao { get; set; }

    // Relação "tem" (obrigatória): o alojamento a que se refere.
    public int AlojamentoId { get; set; }
    public Alojamento alojamento { get; set; }
}
