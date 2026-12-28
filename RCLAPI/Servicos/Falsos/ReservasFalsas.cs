using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// As reservas, sem API. Verifica o mesmo que a API verifica (nunca confiar no que vem da app).
public class ReservasFalsas(ISessaoUtilizador sessao) : IReservasApi
{
    // Não há app de gestão para confirmar as reservas: passado este tempo, confirmam-se sozinhas,
    // para se poder mostrar o pagamento.
    private static readonly TimeSpan TempoAteConfirmar = TimeSpan.FromSeconds(10);

    public async Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados)
    {
        await DadosFalsos.Esperar();
        var conta = await ContaAtualAsync();
        if (conta is null)
            return Falha("NAO_AUTENTICADO");

        lock (DadosFalsos.Trinco)
        {
            var alojamento = DadosFalsos.Alojamentos.FirstOrDefault(a => a.Id == dados.AlojamentoId);
            if (alojamento is null)
                return Falha("NAO_ENCONTRADO");
            if (dados.DataSaida <= dados.DataEntrada || dados.DataEntrada < DateTime.Today)
                return Falha("DADOS_INVALIDOS", "As datas não são válidas.");
            if (dados.Quantidade < 1 || dados.Quantidade > alojamento.Maximo)
                return Falha("SEM_STOCK", $"Só existem {alojamento.Stock} unidades disponíveis deste alojamento.");
            if (dados.NumeroHospedes < 1 || dados.NumeroHospedes > alojamento.Capacidade * dados.Quantidade)
                return Falha("REGRA_NEGOCIO", $"A capacidade máxima é de {alojamento.Capacidade * dados.Quantidade} hóspedes.");

            // O total já tem o IVA de 6% (alojamento): aqui só se separa.
            var noites = (dados.DataSaida - dados.DataEntrada).Days;
            var total = new ItemReserva(alojamento, dados.Quantidade).Valor(noites);
            var subtotal = Math.Round(total / 1.06m, 2);
            var id = DadosFalsos.Reservas.Count + 1;

            var reserva = new ReservaDto
            {
                Id = id,
                Referencia = $"MH-{DateTime.Now.Year}-{id:000000}",
                DataReserva = DateTime.Now,
                AlojamentoId = alojamento.Id,
                Alojamento = alojamento.Nome,
                DataEntrada = dados.DataEntrada,
                DataSaida = dados.DataSaida,
                Noites = noites,
                Quantidade = dados.Quantidade,
                NumeroHospedes = dados.NumeroHospedes,
                PrecoNoite = alojamento.PrecoNoite,
                Desconto = alojamento.Desconto,
                Subtotal = subtotal,
                TaxaIVA = 6,
                ValorIVA = total - subtotal,
                Total = total,
                Estado = EstadoReserva.Pendente
            };

            alojamento.Stock -= dados.Quantidade;
            DadosFalsos.Reservas.Add((conta, reserva));
            return ResultadoApi<ReservaDto>.Ok(reserva);
        }
    }

    public async Task<ResultadoApi<List<ReservaDto>>> ListarAsync()
    {
        await DadosFalsos.Esperar();
        var conta = await ContaAtualAsync();
        if (conta is null)
            return ResultadoApi<List<ReservaDto>>.Falha("NAO_AUTENTICADO", MensagensErro.Traduzir("NAO_AUTENTICADO"));

        lock (DadosFalsos.Trinco)
        {
            var minhas = DadosFalsos.Reservas.Where(r => r.Conta == conta).Select(r => r.Reserva).ToList();
            minhas.ForEach(ConfirmarSePassouTempo);
            return ResultadoApi<List<ReservaDto>>.Ok(minhas);
        }
    }

    public async Task<ResultadoApi<ReservaDto>> ObterAsync(int id)
    {
        await DadosFalsos.Esperar();
        var conta = await ContaAtualAsync();
        if (conta is null)
            return Falha("NAO_AUTENTICADO");

        lock (DadosFalsos.Trinco)
        {
            var reserva = Procurar(conta, id);
            return reserva is null ? Falha("NAO_ENCONTRADO") : ResultadoApi<ReservaDto>.Ok(reserva);
        }
    }

    public async Task<ResultadoApi<ReservaDto>> PagarAsync(int id, PagamentoDto pagamento)
    {
        // O "banco" demora um pouco a responder.
        await Task.Delay(1500);
        var conta = await ContaAtualAsync();
        if (conta is null)
            return Falha("NAO_AUTENTICADO");

        lock (DadosFalsos.Trinco)
        {
            var reserva = Procurar(conta, id);
            if (reserva is null)
                return Falha("NAO_ENCONTRADO");
            if (!reserva.PodePagar)
                return Falha("REGRA_NEGOCIO", "A reserva tem de estar confirmada para poder ser paga.");

            reserva.Estado = EstadoReserva.Paga;
            reserva.Recibo = new ReciboDto
            {
                NumeroRecibo = $"REC-{DateTime.Now.Year}-{id:000000}",
                DataPagamento = DateTime.Now,
                NomeCliente = conta.Nome,
                NIF = conta.Nif,
                MoradaFaturacao = conta.Morada,
                Total = reserva.Total,
                MetodoPagamento = pagamento.Metodo
            };
            return ResultadoApi<ReservaDto>.Ok(reserva);
        }
    }

    // Só as reservas DESTE cliente: a de outro conta como "não encontrada".
    private static ReservaDto? Procurar(ContaFalsa conta, int id)
    {
        var reserva = DadosFalsos.Reservas.FirstOrDefault(r => r.Conta == conta && r.Reserva.Id == id).Reserva;
        if (reserva is not null)
            ConfirmarSePassouTempo(reserva);
        return reserva;
    }

    private static void ConfirmarSePassouTempo(ReservaDto reserva)
    {
        if (reserva.Estado == EstadoReserva.Pendente && DateTime.Now - reserva.DataReserva > TempoAteConfirmar)
            reserva.Estado = EstadoReserva.Confirmada;
    }

    // De quem é o token? Se a app reiniciou, o token já não existe: a sessão acaba,
    // tal como a ApiClienteBase faz quando a API responde 401.
    private async Task<ContaFalsa?> ContaAtualAsync()
    {
        var token = await sessao.ObterTokenAsync();
        lock (DadosFalsos.Trinco)
            if (token is not null && DadosFalsos.Sessoes.TryGetValue(token, out var conta))
                return conta;

        await sessao.TerminarAsync();
        return null;
    }

    private static ResultadoApi<ReservaDto> Falha(string codigo, string? mensagem = null) =>
        ResultadoApi<ReservaDto>.Falha(codigo, MensagensErro.Traduzir(codigo, mensagem));
}
