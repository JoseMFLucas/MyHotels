using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace RCLAPI.Servicos;

// A base de todos os serviços que falam com a API (AlojamentosApi, ReservasApi, ...).
// Faz o pedido, e transforma QUALQUER resposta num ResultadoApi:
//   2xx                → Ok, com os dados lidos do JSON;
//   4xx/5xx            → Falha, com o "codigo" e a "mensagem" que a API mandou;
//   sem ligação        → Falha SEM_LIGACAO;
//   demorou demasiado  → Falha SEM_RESPOSTA.
// Assim, nenhuma exceção chega às páginas.
//
// Os serviços que precisam de sessão (as reservas) passam também a ISessaoUtilizador.
// Com ela, esta classe junta o token a cada pedido ("Authorization: Bearer eyJ...") e, se a API
// responder 401 (o token expirou), termina a sessão. O catálogo é público e não a passa.
public abstract class ApiClienteBase(IHttpClientFactory fabrica, ISessaoUtilizador? sessao = null)
{
    protected Task<ResultadoApi<T>> GetAsync<T>(string endereco) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Get, endereco));

    // JsonContent.Create: converte o objeto em JSON, com as regras da Web ("Quantidade" → "quantidade").
    protected Task<ResultadoApi<T>> PostAsync<T>(string endereco, object corpo) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Post, endereco) { Content = JsonContent.Create(corpo) });

    // O coração da classe: envia um pedido e traduz a resposta.
    private async Task<ResultadoApi<T>> EnviarAsync<T>(HttpRequestMessage pedido)
    {
        // O HttpClient com o endereço da API e o header do Dev Tunnel (registado no Program.cs / MauiProgram.cs).
        var http = fabrica.CreateClient(AppConfig.ApiClientName);

        try
        {
            // Com sessão iniciada, o pedido leva o token.
            if (sessao is not null && await sessao.ObterTokenAsync() is string token)
                pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var resposta = await http.SendAsync(pedido);

            if (resposta.IsSuccessStatusCode)
            {
                // ReadFromJsonAsync: lê o JSON para um T. Usa as regras da Web: "nome" no JSON → Nome no C#.
                var dados = await resposta.Content.ReadFromJsonAsync<T>();
                return ResultadoApi<T>.Ok(dados!);
            }

            // 401: o token já não vale. A sessão acaba e o cliente tem de entrar outra vez.
            if (resposta.StatusCode == HttpStatusCode.Unauthorized && sessao is not null)
                await sessao.TerminarAsync();

            return await FalhaDaRespostaAsync<T>(resposta);
        }
        catch (HttpRequestException)
        {
            // Não chegou resposta nenhuma: API parada, endereço errado, sem internet, túnel em baixo.
            return Falha<T>(MensagensErro.SemLigacao);
        }
        catch (TaskCanceledException)
        {
            // Passou o tempo máximo (Timeout do HttpClient) sem resposta.
            return Falha<T>(MensagensErro.SemResposta);
        }
        catch (JsonException)
        {
            // Chegou uma resposta, mas o JSON não é o que esperávamos.
            return Falha<T>(MensagensErro.RespostaInvalida);
        }
    }

    // Uma resposta de erro da API: lê o corpo e fica com o "codigo" e a "mensagem".
    private static async Task<ResultadoApi<T>> FalhaDaRespostaAsync<T>(HttpResponseMessage resposta)
    {
        ErroDaApi? erro = null;
        try
        {
            erro = await resposta.Content.ReadFromJsonAsync<ErroDaApi>();
        }
        catch (Exception)
        {
            // Sem corpo (o 401 vem vazio), ou não era JSON (a página de erro do Dev Tunnel).
        }

        // Sem "codigo": um código a partir do status.
        var codigo = erro?.Codigo ?? CodigoDoStatus(resposta.StatusCode);

        // Num 400 de validação, o ASP.NET manda as frases de cada campo em "errors".
        var mensagem = erro?.Errors is { Count: > 0 } erros
            ? string.Join(" ", erros.Values.SelectMany(frases => frases))
            : erro?.Mensagem;

        return ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo, mensagem));
    }

    private static ResultadoApi<T> Falha<T>(string codigo) =>
        ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo));

    private static string CodigoDoStatus(HttpStatusCode status) => status switch
    {
        HttpStatusCode.BadRequest => "DADOS_INVALIDOS",
        HttpStatusCode.Unauthorized => "NAO_AUTENTICADO",
        HttpStatusCode.Forbidden => "NAO_AUTORIZADO",
        HttpStatusCode.NotFound => "NAO_ENCONTRADO",
        >= HttpStatusCode.InternalServerError => "ERRO_INTERNO",
        _ => MensagensErro.RespostaInvalida
    };

    // Os campos do corpo de erro que nos interessam.
    private class ErroDaApi
    {
        public string? Codigo { get; set; }
        public string? Mensagem { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
