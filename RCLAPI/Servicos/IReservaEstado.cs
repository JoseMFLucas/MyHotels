using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// A reserva que o cliente está a preparar (o "carrinho" do MyHotels), partilhada por toda a app:
// os botões Reservar, o contador da barra de topo e a página A minha reserva.
// Não precisa de sessão: o enunciado deixa o anónimo escolher tudo e só pede login ao finalizar.
public interface IReservaEstado
{
    // Avisa quem estiver a mostrar alguma coisa de que a reserva mudou.
    event Action? Mudou;

    // Quantas unidades há na reserva (para o contador do topo): 2 duplos + 1 suite = 3.
    int Total { get; }

    // Lê o que ficou guardado no dispositivo. Pode ser chamado muitas vezes: só lê da primeira.
    Task CarregarAsync();

    // A quantidade deste alojamento na reserva (0 se não estiver).
    int QuantidadeDe(int alojamentoId);

    // O nome do outro hotel, se a reserva já tiver alojamentos de um hotel diferente; senão, null.
    string? OutroHotel(AlojamentoDto alojamento);

    // Põe o alojamento na reserva com esta quantidade (ou muda a que lá está).
    // Recusa alojamentos esgotados, quantidades a mais e alojamentos de outro hotel.
    Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade);

    Task RemoverAsync(int alojamentoId);

    // As datas e o número de hóspedes.
    Task DefinirEstadiaAsync(DateOnly checkIn, DateOnly checkOut, int hospedes);

    // Tudo pronto a mostrar, com os preços e as quantidades atuais.
    Task<ResultadoApi<ReservaDetalhe>> ObterDetalheAsync();

    // Esvazia a reserva (depois de finalizada, ou para começar noutro hotel).
    Task LimparAsync();
}

// Uma linha pronta a mostrar: o alojamento (com o preço de agora) e a quantidade.
public record ItemReserva(AlojamentoDto Alojamento, int Quantidade)
{
    // A mesma conta que a API faz: noites × unidades, menos o desconto, e só no fim arredonda.
    public decimal Valor(int noites) =>
        Math.Round(Alojamento.PrecoNoite * noites * Quantidade * (1 - Alojamento.Desconto / 100m), 2);

    public int Lotacao => Alojamento.Capacidade * Quantidade;
}

// A reserva completa, para as páginas A minha reserva e Finalizar.
public record ReservaDetalhe(List<ItemReserva> Itens, List<string> Avisos,
    DateOnly CheckIn, DateOnly CheckOut, int Hospedes)
{
    public string Hotel => Itens.FirstOrDefault()?.Alojamento.Hotel ?? "";
    public int Noites => Math.Max(0, CheckOut.DayNumber - CheckIn.DayNumber);
    public int Lotacao => Itens.Sum(i => i.Lotacao);
    public decimal Total => Itens.Sum(i => i.Valor(Noites));

    // O que impede a reserva de avançar, em português; null se estiver tudo bem.
    // A API volta a verificar tudo: isto só serve para avisar o cliente mais cedo.
    public string? Problema =>
        CheckIn < DateOnly.FromDateTime(DateTime.Today) ? "O check-in não pode ser no passado."
        : CheckOut <= CheckIn ? "O check-out tem de ser depois do check-in."
        : Hospedes < Itens.Count ? $"Indica pelo menos {Itens.Count} {(Itens.Count == 1 ? "hóspede" : "hóspedes: um por cada alojamento")}."
        : Hospedes > Lotacao ? $"Os alojamentos escolhidos levam no máximo {Lotacao} {(Lotacao == 1 ? "pessoa" : "pessoas")}."
        : null;

    // A API guarda cada alojamento numa reserva própria, com os seus hóspedes: é preciso distribuí-los.
    // Põe um em cada alojamento e depois enche-os por ordem, até à lotação de cada um.
    // Ex.: 3 hóspedes em (duplo, suite) → 2 no duplo e 1 na suite.
    public List<int> DistribuirHospedes()
    {
        var porAlojamento = Itens.Select(_ => 1).ToList();
        var restantes = Hospedes - Itens.Count;
        for (var i = 0; i < Itens.Count && restantes > 0; i++)
        {
            var cabem = Math.Min(restantes, Itens[i].Lotacao - 1);
            porAlojamento[i] += cabem;
            restantes -= cabem;
        }
        return porAlojamento;
    }
}
