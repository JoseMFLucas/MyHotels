namespace RCLAPI.Servicos;

// Os favoritos guardados no dispositivo (localStorage): só os nomes dos hotéis.
public class FavoritosLocais(IArmazenamentoLocal armazenamento) : IFavoritosEstado
{
    private const string Chave = "myhotels.favoritos";

    // HashSet: uma coleção sem repetidos, rápida a responder "este está lá?".
    private HashSet<string> hoteis = [];
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => hoteis.Count;

    // "??=": só lê da primeira vez; as chamadas seguintes esperam pela mesma leitura.
    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        hoteis = await armazenamento.LerAsync<HashSet<string>>(Chave) ?? [];
        Mudou?.Invoke();
    }

    public bool EFavorito(string hotel) => hoteis.Contains(hotel);

    public async Task<bool> AlternarAsync(string hotel)
    {
        await CarregarAsync();

        // Remove devolve false se não estava lá: nesse caso, acrescenta.
        var ficouFavorito = !hoteis.Remove(hotel);
        if (ficouFavorito)
            hoteis.Add(hotel);

        await armazenamento.GuardarAsync(Chave, hoteis);
        Mudou?.Invoke();
        return ficouFavorito;
    }
}
