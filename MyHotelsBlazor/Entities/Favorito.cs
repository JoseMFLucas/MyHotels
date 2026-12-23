using Microsoft.EntityFrameworkCore;
using MyHotelsBlazor.Data;

namespace MyHotelsBlazor.Entities;

// Relação "favorito" (N:M entre Utilizador e Estabelecimento), com DataAdicionado.
// Tabela Favoritos.
[PrimaryKey(nameof(UtilizadorId), nameof(EstabelecimentoId))]
public class Favorito
{
    public string UtilizadorId { get; set; } = "";
    public ApplicationUser utilizador { get; set; }

    public int EstabelecimentoId { get; set; }
    public Estabelecimento estabelecimento { get; set; }

    public DateTime DataAdicionado { get; set; }
}
