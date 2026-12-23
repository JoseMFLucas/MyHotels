using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyHotelsBlazor.Entities;

// Relação "inclui" (N:M entre Reserva e Alojamento): cada linha da reserva.
// Guarda o preço da noite no momento da reserva, para não mudar se o preço do
// alojamento mudar depois. Tabela ReservasAlojamentos.
[PrimaryKey(nameof(ReservaId), nameof(AlojamentoId))]
public class ReservaAlojamento
{
    public int ReservaId { get; set; }
    public Reserva reserva { get; set; }

    public int AlojamentoId { get; set; }
    public Alojamento alojamento { get; set; }

    public int Quantidade { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoNoite { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Subtotal { get; set; }
}
