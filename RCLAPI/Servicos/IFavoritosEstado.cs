namespace RCLAPI.Servicos;

// Os hotéis favoritos, guardados no dispositivo do cliente.
// Quando mudam, o evento Mudou avisa o ♡ dos cartões, o contador do topo e a página Favoritos.
public interface IFavoritosEstado
{
    event Action? Mudou;

    // Quantos favoritos há (para o contador do topo).
    int Total { get; }

    // Lê o que está guardado. Pode ser chamado muitas vezes: só lê da primeira.
    Task CarregarAsync();

    bool EFavorito(string hotel);

    // Marca ou desmarca. Devolve true se ficou favorito.
    Task<bool> AlternarAsync(string hotel);
}
