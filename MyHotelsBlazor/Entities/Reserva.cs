using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using MyHotelsBlazor.Data;

namespace MyHotelsBlazor.Entities;

// Uma reserva feita por um cliente. Tabela Reservas.
public class Reserva
{
    public int Id { get; set; }

    // Código que se mostra ao cliente (ex.: "MH-2026-000123").
    [StringLength(30)]
    [Required]
    public string? Codigo { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }

    public int NumeroHospedes { get; set; }

    // "Pendente", "Confirmada", "Rejeitada", "Paga", "Cancelada", "Concluida".
    [StringLength(30)]
    [Required]
    public string? Estado { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ValorTotal { get; set; }

    [StringLength(1000)]
    public string? Observacoes { get; set; }

    // Atributo derivado do modelo ER: calcula-se a partir das datas.
    // [NotMapped]: não tem coluna na tabela.
    [NotMapped]
    public int NumeroNoites => CheckOut.DayNumber - CheckIn.DayNumber;

    // Relação "gera" (obrigatória): o cliente que fez a reserva.
    [Required]
    public string? UtilizadorId { get; set; }
    public ApplicationUser utilizador { get; set; }

    // Relação "inclui": as linhas da reserva (alojamentos e quantidades).
    public ICollection<ReservaAlojamento>? alojamentos { get; set; }

    [JsonIgnore]
    public ICollection<Pagamento>? pagamentos { get; set; }
}
