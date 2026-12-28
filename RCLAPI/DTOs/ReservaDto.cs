using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// ---------- As reservas, como viajam entre a app e a API ----------

// Os estados de uma reserva. Os números são os da API: no JSON o estado vem como número.
// O caminho normal: Pendente → (a gestão confirma) → Confirmada → (o cliente paga) → Paga → Concluida.
public enum EstadoReserva
{
    Pendente = 1,
    Confirmada = 2,
    Rejeitada = 3,
    Paga = 4,
    Cancelada = 5,
    Concluida = 6
}

public enum MetodoPagamento
{
    CartaoCredito = 1,
    MbWay = 2,
    TransferenciaBancaria = 3,
    DinheiroNaRececao = 4
}

// O pedido para criar uma reserva (POST /api/Reservas): os alojamentos, todos do mesmo hotel,
// e quantas unidades de cada um.
// Não leva preços nem o cliente: os preços são os da base de dados e o cliente é o do token.
// Se fossem no pedido, alguém podia reservar uma suite por 1 €, ou em nome de outra pessoa.
public record CriarReservaDto(List<CriarItemDto> Itens, DateTime DataEntrada, DateTime DataSaida,
    int NumeroHospedes, string? Observacoes);

public record CriarItemDto(int AlojamentoId, int Quantidade);

// Um alojamento dentro de uma reserva já feita, com o preço que tinha nesse momento.
public class ItemReservaDto
{
    public int AlojamentoId { get; set; }
    public string Alojamento { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal PrecoNoite { get; set; }
    public decimal Desconto { get; set; }
    public decimal Total { get; set; }

    // Só o nome do quarto: o do hotel já está na reserva.
    public string NomeCurto => Alojamento.Split(" — ")[^1].Trim();
}

// Uma reserva já feita (GET /api/Reservas/minhas e GET /api/Reservas/{id}).
public class ReservaDto
{
    public int Id { get; set; }

    // O código que se mostra ao cliente: "MH-2026-000123".
    public string Referencia { get; set; } = "";
    public DateTime DataReserva { get; set; }

    public string Hotel { get; set; } = "";
    public List<ItemReservaDto> Itens { get; set; } = [];

    public DateTime DataEntrada { get; set; }
    public DateTime DataSaida { get; set; }
    public int Noites { get; set; }
    public int NumeroHospedes { get; set; }

    // Os valores ficam guardados na reserva: se o preço do quarto mudar amanhã, esta não muda.
    public decimal Subtotal { get; set; }
    public decimal TaxaIVA { get; set; }
    public decimal ValorIVA { get; set; }
    public decimal Total { get; set; }

    public EstadoReserva Estado { get; set; }

    // null enquanto não for paga.
    public ReciboDto? Recibo { get; set; }

    // A regra da API: só se paga uma reserva que o hotel já confirmou.
    public bool PodePagar => Estado == EstadoReserva.Confirmada;
}

// O recibo que a API emite quando a reserva é paga.
public class ReciboDto
{
    public string NumeroRecibo { get; set; } = "";
    public DateTime? DataPagamento { get; set; }
    public string NomeCliente { get; set; } = "";
    public string? NIF { get; set; }
    public string? MoradaFaturacao { get; set; }
    public decimal Total { get; set; }
    public MetodoPagamento MetodoPagamento { get; set; }

    // Os documentos da reserva já foram enviados pela gestão?
    public bool Expedido { get; set; }
}

// O pagamento simulado (POST /api/Reservas/{id}/pagar), e o modelo do formulário Pagar.
public class PagamentoDto : IValidatableObject
{
    public MetodoPagamento Metodo { get; set; } = MetodoPagamento.MbWay;

    // Só para o cartão. Já vem escrito um número de teste: nunca se pede um cartão verdadeiro.
    public string? NumeroCartao { get; set; } = "4111111111111111";

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Metodo == MetodoPagamento.CartaoCredito && (NumeroCartao is null || NumeroCartao.Length != 16 || !NumeroCartao.All(char.IsDigit)))
            yield return new ValidationResult("O número do cartão tem 16 algarismos.", [nameof(NumeroCartao)]);
    }
}
