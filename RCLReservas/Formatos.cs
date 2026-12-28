using System.Globalization;
using RCLAPI.DTOs;

namespace RCLReservas;

// Como se mostram valores e datas nas páginas das reservas: um só sítio.
public static class Formatos
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // 12.5 → "12,50 €"
    public static string Euros(decimal valor) => valor.ToString("0.00", Portugues) + " €";

    public static string Dia(DateOnly dia) => dia.ToString("dd/MM/yyyy", Portugues);
    public static string Dia(DateTime dia) => dia.ToString("dd/MM/yyyy", Portugues);

    public static string Quando(DateTime data) => data.ToString("dd/MM/yyyy HH:mm", Portugues);

    public static string Noites(int n) => n == 1 ? "1 noite" : $"{n} noites";

    // O texto para o cliente de cada valor dos enums (que não podem ter espaços nem acentos).
    public static string Metodo(MetodoPagamento metodo) => metodo switch
    {
        MetodoPagamento.CartaoCredito => "Cartão de crédito",
        MetodoPagamento.MbWay => "MB WAY",
        MetodoPagamento.TransferenciaBancaria => "Transferência bancária",
        _ => "Dinheiro na receção"
    };

    public static string Estado(EstadoReserva estado) => estado switch
    {
        EstadoReserva.Pendente => "À espera do hotel",
        EstadoReserva.Confirmada => "Confirmada, por pagar",
        EstadoReserva.Concluida => "Concluída",
        _ => estado.ToString()   // Rejeitada, Paga, Cancelada
    };
}
