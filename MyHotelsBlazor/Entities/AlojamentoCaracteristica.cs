using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MyHotelsBlazor.Entities;

// Relação "tem" (N:M entre Alojamento e Caracteristica), com o atributo Valor.
// Tabela AlojamentosCaracteristicas.
[PrimaryKey(nameof(AlojamentoId), nameof(CaracteristicaId))]
public class AlojamentoCaracteristica
{
    public int AlojamentoId { get; set; }
    public Alojamento alojamento { get; set; }

    public int CaracteristicaId { get; set; }
    public Caracteristica caracteristica { get; set; }

    // Ex.: "2 camas de casal", "55 polegadas".
    [StringLength(100)]
    public string? Valor { get; set; }
}
