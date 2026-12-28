using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Uma linha guardada: que alojamento e quantos.
public record LinhaReserva(int AlojamentoId, int Quantidade);

// A reserva em preparação, guardada no dispositivo (localStorage), como o CarrinhoLocal da ficha 8.
// Guarda-se o mínimo: ids, quantidades, datas e hóspedes. Os preços nunca se guardam:
// vêm sempre da API, para o cliente nunca ver um preço antigo.
public class ReservaLocal(IArmazenamentoLocal armazenamento, IAlojamentosApi alojamentosApi) : IReservaEstado
{
    private const string Chave = "myhotels.reserva";

    // O que fica escrito no localStorage, em JSON.
    private class DadosGuardados
    {
        // O hotel desta reserva (vazio: ainda não há nenhum).
        public string Hotel { get; set; } = "";
        public List<LinhaReserva> Linhas { get; set; } = [];

        // Por omissão: de amanhã até depois de amanhã, 1 hóspede.
        public DateOnly CheckIn { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        public DateOnly CheckOut { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddDays(2);
        public int Hospedes { get; set; } = 1;
    }

    private DadosGuardados dados = new();
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => dados.Linhas.Sum(l => l.Quantidade);

    // "??=": só lê da primeira vez; as chamadas seguintes esperam pela mesma leitura.
    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        dados = await armazenamento.LerAsync<DadosGuardados>(Chave) ?? new();
        Mudou?.Invoke();
    }

    public int QuantidadeDe(int alojamentoId) =>
        dados.Linhas.FirstOrDefault(l => l.AlojamentoId == alojamentoId)?.Quantidade ?? 0;

    public string? OutroHotel(AlojamentoDto alojamento) =>
        dados.Linhas.Count > 0 && dados.Hotel != alojamento.Hotel ? dados.Hotel : null;

    public async Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade)
    {
        await CarregarAsync();

        // A regra do enunciado: uma reserva só tem alojamentos de um hotel.
        if (OutroHotel(alojamento) is string outro)
            return ResultadoApi.Falha("OUTRO_HOTEL", $"A tua reserva é do {outro}. Cada reserva é só de um hotel.");
        if (!alojamento.PodeReservar)
            return ResultadoApi.Falha("SEM_STOCK", $"{alojamento.NomeCurto} não está disponível para reserva.");
        if (quantidade < 1)
            return ResultadoApi.Falha("QUANTIDADE_INVALIDA", "A quantidade tem de ser pelo menos 1.");
        if (quantidade > alojamento.Maximo)
            return ResultadoApi.Falha("SEM_STOCK", $"Só podes reservar até {alojamento.Maximo} de {alojamento.NomeCurto}.");

        dados.Hotel = alojamento.Hotel;

        // Já lá está: troca a linha no mesmo sítio. Não está: acrescenta.
        var linha = new LinhaReserva(alojamento.Id, quantidade);
        var posicao = dados.Linhas.FindIndex(l => l.AlojamentoId == alojamento.Id);
        if (posicao >= 0)
            dados.Linhas[posicao] = linha;
        else
            dados.Linhas.Add(linha);

        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task RemoverAsync(int alojamentoId)
    {
        await CarregarAsync();
        if (dados.Linhas.RemoveAll(l => l.AlojamentoId == alojamentoId) > 0)
            await GuardarAsync();
    }

    public async Task DefinirEstadiaAsync(DateOnly checkIn, DateOnly checkOut, int hospedes)
    {
        await CarregarAsync();
        dados.CheckIn = checkIn;
        dados.CheckOut = checkOut;
        dados.Hospedes = hospedes;
        await GuardarAsync();
    }

    public async Task<ResultadoApi<ReservaDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();

        var itens = new List<ItemReserva>();
        var avisos = new List<string>();

        if (dados.Linhas.Count > 0)
        {
            // Um só pedido, com todos os alojamentos e os preços de agora.
            var resultado = await alojamentosApi.ObterTodosAsync();
            if (!resultado.Sucesso)
                return ResultadoApi<ReservaDetalhe>.Falha(resultado.Codigo!, resultado.Mensagem!);

            var alojamentos = resultado.Dados!.ToDictionary(a => a.Id);

            foreach (var linha in dados.Linhas)
            {
                // Pode ter sido apagado ou desativado na gestão desde que o cliente o escolheu.
                if (!alojamentos.TryGetValue(linha.AlojamentoId, out var alojamento) || !alojamento.PodeReservar)
                {
                    avisos.Add($"{alojamento?.NomeCurto ?? "Um alojamento"} deixou de estar disponível e saiu da reserva.");
                    continue;
                }

                var quantidade = Math.Min(linha.Quantidade, alojamento.Maximo);
                if (quantidade < linha.Quantidade)
                    avisos.Add($"Só temos {quantidade} de {alojamento.NomeCurto}. Ajustámos a quantidade.");

                itens.Add(new ItemReserva(alojamento, quantidade));
            }

            // Se alguma coisa foi corrigida, o que está guardado também se corrige.
            if (avisos.Count > 0)
            {
                dados.Linhas = itens.Select(i => new LinhaReserva(i.Alojamento.Id, i.Quantidade)).ToList();
                await GuardarAsync();
            }
        }

        return ResultadoApi<ReservaDetalhe>.Ok(
            new ReservaDetalhe(itens, avisos, dados.CheckIn, dados.CheckOut, dados.Hospedes));
    }

    public async Task LimparAsync()
    {
        dados = new();
        await armazenamento.ApagarAsync(Chave);
        Mudou?.Invoke();
    }

    private async Task GuardarAsync()
    {
        await armazenamento.GuardarAsync(Chave, dados);
        Mudou?.Invoke();
    }
}
