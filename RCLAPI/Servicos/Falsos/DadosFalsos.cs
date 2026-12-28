using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// Dados inventados, em memória, para o frontend funcionar sem a API (AppConfig.UsarDadosFalsos = true).
// Têm a mesma forma dos que a API manda. É a mesma ideia da ficha 2 (App Utilidades).
// static: um só para a aplicação inteira. Reiniciar a app volta ao início.
public static class DadosFalsos
{
    public static readonly List<CategoriaDto> Categorias =
    [
        new() { Id = 1, Nome = "Hotel" },
        new() { Id = 2, Nome = "Aparthotel" },
        new() { Id = 3, Nome = "Pousada" }
    ];

    // As subcategorias.
    public static readonly List<CategoriaDto> Tipos =
    [
        new() { Id = 1, Nome = "Quarto Individual" },
        new() { Id = 2, Nome = "Quarto Duplo" },
        new() { Id = 3, Nome = "Suite" },
        new() { Id = 4, Nome = "Apartamento" }
    ];

    private const string SoQuarto = "Só quarto";
    private const string PequenoAlmoco = "Quarto com pequeno-almoço";
    private const string MeiaPensao = "Meia pensão";

    // nome, categoria, tipo, preço, desconto, stock, capacidade, estrelas, modo, cancelamento grátis, morada
    public static readonly List<AlojamentoDto> Alojamentos =
    [
        Criar(1, "Hotel Baixa — Individual Standard", 1, 1, 55m, 0, 6, 1, 4, SoQuarto, true, "Rua Ferreira Borges, 20 — 3000-180 Coimbra, Portugal"),
        Criar(2, "Hotel Baixa — Duplo Superior", 1, 2, 89m, 5, 8, 2, 4, PequenoAlmoco, true, "Rua Ferreira Borges, 20 — 3000-180 Coimbra, Portugal"),
        Criar(3, "Hotel Baixa — Suite Universidade", 1, 3, 149m, 10, 2, 3, 5, MeiaPensao, false, "Rua Ferreira Borges, 20 — 3000-180 Coimbra, Portugal"),
        Criar(4, "Hotel Ribeira — Duplo Vista Rio", 1, 2, 129m, 5, 5, 2, 5, PequenoAlmoco, true, "Cais da Ribeira, 8 — 4050-510 Porto, Portugal"),
        Criar(5, "Hotel Ribeira — Suite do Douro", 1, 3, 219m, 10, 1, 3, 5, MeiaPensao, false, "Cais da Ribeira, 8 — 4050-510 Porto, Portugal"),
        Criar(6, "Hotel Ribeira — Individual Económico", 1, 1, 69m, 0, 0, 1, 4, SoQuarto, true, "Cais da Ribeira, 8 — 4050-510 Porto, Portugal"),
        Criar(7, "Aparthotel Algarve Mar — Apartamento T1", 2, 4, 110m, 0, 7, 4, 4, SoQuarto, true, "Avenida da Praia, 100 — 8200-001 Albufeira, Portugal"),
        Criar(8, "Aparthotel Algarve Mar — T2 Vista Mar", 2, 4, 165m, 0, 3, 6, 4, SoQuarto, false, "Avenida da Praia, 100 — 8200-001 Albufeira, Portugal"),
        Criar(9, "Pousada da Serra — Duplo Clássico", 3, 2, 79m, 5, 10, 2, 3, PequenoAlmoco, true, "Largo da Vila, 3 — 3200-150 Lousã, Portugal"),
        Criar(10, "Pousada da Serra — Suite da Torre", 3, 3, 159m, 10, 2, 3, 4, MeiaPensao, false, "Largo da Vila, 3 — 3200-150 Lousã, Portugal")
    ];

    // Um método auxiliar só para a lista acima ficar curta e legível.
    private static AlojamentoDto Criar(int id, string nome, int categoriaId, int tipoId, decimal preco, decimal desconto,
        int stock, int capacidade, int estrelas, string modo, bool cancelamentoGratuito, string morada)
    {
        var tipo = Tipos.First(t => t.Id == tipoId).Nome;
        return new AlojamentoDto
        {
            Id = id,
            Nome = nome,
            Descricao = $"{tipo} para até {capacidade} {(capacidade == 1 ? "pessoa" : "pessoas")}, com Wi-Fi e ar condicionado.",
            // As imagens de demonstração vêm com a app (RCLComum/wwwroot/images/demo).
            ImagemUrl = $"_content/RCLComum/images/demo/tipo-{tipoId}.svg",
            PrecoNoite = preco,
            Desconto = desconto,
            PrecoComDesconto = Math.Round(preco * (1 - desconto / 100m), 2),
            Stock = stock,
            DisponivelParaReserva = true,
            Capacidade = capacidade,
            Estrelas = estrelas,
            CategoriaId = categoriaId,
            Categoria = Categorias.First(c => c.Id == categoriaId).Nome,
            TipoAlojamentoId = tipoId,
            TipoAlojamento = tipo,
            ModoDisponibilizacao = modo,
            CancelamentoGratuito = cancelamentoGratuito,
            Morada = morada
        };
    }

    // ---------- O que muda enquanto a app corre ----------

    // Uma conta já aprovada, para se poder entrar sem a app de gestão.
    public static readonly List<ContaFalsa> Contas =
    [
        new("cliente@myhotels.pt", "Cliente.2026", "Ana Silva", "123456789", "Rua do Sol, 10, 3000-123 Coimbra", Aprovada: true)
    ];

    // Token → conta. Aqui o token é só um texto ao acaso; o da API é um JWT verdadeiro.
    public static readonly Dictionary<string, ContaFalsa> Sessoes = [];

    // Cada reserva com a conta a que pertence.
    public static readonly List<(ContaFalsa Conta, ReservaDto Reserva)> Reservas = [];

    // Na Web há vários clientes ao mesmo tempo: "lock (Trinco)" deixa mexer um de cada vez.
    public static readonly object Trinco = new();

    // Finge a espera de uma rede verdadeira, para se ver o <Carregando /> a funcionar.
    public static Task Esperar() => Task.Delay(300);
}

// Password em texto simples só porque é a brincar. A sério, o Identity guarda um hash.
public record ContaFalsa(string Email, string Password, string Nome, string Nif, string Morada, bool Aprovada);
