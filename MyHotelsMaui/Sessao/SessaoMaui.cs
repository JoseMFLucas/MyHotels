using System.Text.Json;
using Microsoft.Maui.Storage;
using RCLAPI.DTOs;
using RCLAPI.Servicos;

namespace MyHotelsMaui.Sessao;

// A sessão no MAUI. Aqui não há servidor do frontend nem cookies: a app fala diretamente
// com a API, e guarda o token no SecureStorage do sistema operativo, que o cifra:
//   Android: Keystore · iOS: Keychain · Windows: DPAPI (ligado à conta do Windows).
// (O localStorage NÃO serve para isto: é texto simples, como num browser.)
public class SessaoMaui(IAutenticacaoApi autenticacao) : ISessaoUtilizador
{
    private const string Chave = "myhotels.sessao";

    // A sessão em memória, para não ir ao SecureStorage em cada pedido.
    private SessaoDto? atual;
    private bool jaLida;

    // Alguém entrou ou a sessão acabou (o EstadoAutenticacaoMaui ouve-o).
    public event Action? Mudou;

    // A sessão atual, ou null se ninguém tiver entrado.
    public async Task<SessaoDto?> ObterAsync()
    {
        // Só da primeira vez: lê o que ficou guardado (a app pode ter sido fechada com a sessão aberta).
        if (!jaLida)
        {
            jaLida = true;
            try
            {
                var json = await SecureStorage.Default.GetAsync(Chave);
                atual = string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<SessaoDto>(json);
            }
            catch (Exception)
            {
                // SecureStorage indisponível, ou dados estragados: começa sem sessão, em vez de rebentar.
                atual = null;
            }
        }
        return atual;
    }

    public async Task<string?> ObterTokenAsync() => (await ObterAsync())?.Token;

    // Entrar: chamado pela página Entrar do MAUI. Pede o token à API e guarda-o.
    public async Task<ResultadoApi> EntrarAsync(EntrarDto dados)
    {
        var resultado = await autenticacao.EntrarAsync(dados);
        if (!resultado.Sucesso)
            return resultado;

        atual = resultado.Dados!;
        jaLida = true;
        // O SecureStorage só guarda texto: a sessão vai em JSON.
        await SecureStorage.Default.SetAsync(Chave, JsonSerializer.Serialize(atual));

        // O EstadoAutenticacaoMaui avisa os componentes: o topo passa a "Olá, Ana".
        Mudou?.Invoke();
        return ResultadoApi.Ok();
    }

    public Task TerminarAsync()
    {
        SecureStorage.Default.Remove(Chave);
        atual = null;
        jaLida = true;
        Mudou?.Invoke();
        return Task.CompletedTask;
    }

    // Sair é o mesmo que terminar: esquecer o token.
    public Task SairAsync() => TerminarAsync();
}
