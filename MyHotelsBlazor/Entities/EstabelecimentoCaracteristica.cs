using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MyHotelsBlazor.Entities;

// Relação "oferece" (N:M entre Estabelecimento e Caracteristica), com o atributo Detalhe.
// Tabela EstabelecimentosCaracteristicas.
[PrimaryKey(nameof(EstabelecimentoId), nameof(CaracteristicaId))]
public class EstabelecimentoCaracteristica
{
    public int EstabelecimentoId { get; set; }
    public Estabelecimento estabelecimento { get; set; }

    public int CaracteristicaId { get; set; }
    public Caracteristica caracteristica { get; set; }

    // Ex.: "Piscina exterior aquecida, aberta de maio a outubro".
    [StringLength(200)]
    public string? Detalhe { get; set; }
}
