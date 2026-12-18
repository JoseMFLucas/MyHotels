using RCLAPI.DTOs;

namespace RCLAPI.Servicos.Falsos;

// Dados inventados, em memória, para o frontend funcionar ANTES de a API existir.
// É a mesma ideia da ficha 2 (App Utilidades), que também inventava os dados.
// Quando a API estiver pronta, muda-se AppConfig.UsarDadosFalsos para false e estes dados deixam de ser usados.
// Os nomes seguem o vosso MER: Estabelecimento, Categoria, Alojamento, Característica.
public static class DadosFalsos
{
    public static readonly List<EstabelecimentoDto> Hoteis =
    [
        new() { Id = 1, Nome = "MyHotels Coimbra Centro", Tipo = "Hotel", Estrelas = 4, Cidade = "Coimbra",
                Descricao = "No coração da Baixa, a 5 minutos da Universidade." },
        new() { Id = 2, Nome = "MyHotels Porto Ribeira", Tipo = "Hotel", Estrelas = 5, Cidade = "Porto",
                Descricao = "Vista para o Douro e pequeno-almoço no terraço." },
        new() { Id = 3, Nome = "MyHotels Algarve Mar", Tipo = "Aparthotel", Estrelas = 4, Cidade = "Albufeira",
                Descricao = "Apartamentos a 200 metros da praia, com piscina." },
        new() { Id = 4, Nome = "MyHotels Lisboa Chiado", Tipo = "Hotel", Estrelas = 3, Cidade = "Lisboa",
                Descricao = "Simples e bem localizado, perto do metro." }
    ];

    public static readonly List<CategoriaDto> Categorias =
    [
        new() { Id = 1, Nome = "Quarto Individual", Ordem = 1 },
        new() { Id = 2, Nome = "Quarto Duplo", Ordem = 2 },
        new() { Id = 3, Nome = "Suite", Ordem = 3 },
        new() { Id = 4, Nome = "Apartamento", Ordem = 4 }
    ];

    public static readonly List<AlojamentoDto> Alojamentos =
    [
        Criar(1, "Individual Standard", 1, 1, 55m, 1, 1, 14, 6, ["Wi-Fi", "Ar condicionado"]),
        Criar(2, "Duplo Superior", 1, 2, 89m, 2, 1, 22, 8, ["Wi-Fi", "Ar condicionado", "Minibar"]),
        Criar(3, "Suite Universidade", 1, 3, 149m, 3, 2, 40, 2, ["Wi-Fi", "Banheira", "Vista cidade"]),
        Criar(4, "Duplo Vista Rio", 2, 2, 129m, 2, 1, 24, 5, ["Wi-Fi", "Vista rio", "Pequeno-almoço"]),
        Criar(5, "Suite Ribeira", 2, 3, 219m, 3, 2, 48, 1, ["Wi-Fi", "Vista rio", "Jacuzzi", "Pequeno-almoço"]),
        Criar(6, "Individual Económico", 2, 1, 69m, 1, 1, 12, 0, ["Wi-Fi"]),
        Criar(7, "Apartamento T1", 3, 4, 110m, 4, 1, 45, 7, ["Wi-Fi", "Cozinha", "Varanda", "Piscina"]),
        Criar(8, "Apartamento T2 Vista Mar", 3, 4, 165m, 6, 2, 70, 3, ["Wi-Fi", "Cozinha", "Vista mar", "Piscina"]),
        Criar(9, "Duplo Clássico", 4, 2, 79m, 2, 1, 18, 10, ["Wi-Fi", "Ar condicionado"]),
        Criar(10, "Suite Chiado", 4, 3, 159m, 3, 2, 38, 2, ["Wi-Fi", "Varanda", "Minibar"])
    ];

    // Um método auxiliar só para a lista acima ficar curta e legível.
    private static AlojamentoDto Criar(int id, string nome, int hotelId, int categoriaId, decimal preco,
                                       int lotacao, int quartos, int area, int quantidade, List<string> caracteristicas)
    {
        var hotel = Hoteis.First(h => h.Id == hotelId);
        var categoria = Categorias.First(c => c.Id == categoriaId);
        return new AlojamentoDto
        {
            Id = id,
            Nome = nome,
            Descricao = $"{categoria.Nome} no {hotel.Nome}, para até {lotacao} {(lotacao == 1 ? "pessoa" : "pessoas")}.",
            PrecoNoite = preco,
            LotacaoMax = lotacao,
            NumeroQuartos = quartos,
            AreaM2 = area,
            Quantidade = quantidade,
            Disponivel = quantidade > 0,
            Estabelecimento = new ReferenciaDto { Id = hotel.Id, Nome = hotel.Nome },
            Categoria = new ReferenciaDto { Id = categoria.Id, Nome = categoria.Nome },
            Caracteristicas = caracteristicas
        };
    }

    // Finge a espera de uma rede verdadeira, para se ver o <Carregando /> a funcionar.
    public static Task Esperar() => Task.Delay(300);
}
