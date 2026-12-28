using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RCLAPI.DTOs;
using RCLAPI.Servicos;

namespace MyHotelsWeb.Sessao;

// O "cofre" das sessões, na memória do SERVIDOR do frontend (o MyHotelsWeb).
// Cada cliente que entra fica com uma gaveta: o número da gaveta vai no cookie do browser;
// o token JWT fica aqui dentro. O browser nunca o recebe.
// Singleton (no Program.cs): um só cofre para o servidor inteiro.
// ConcurrentDictionary: um dicionário que aguenta vários pedidos a mexer-lhe ao mesmo tempo.
// Limitação conhecida: é memória. Reiniciar o MyHotelsWeb esvazia o cofre e é preciso entrar outra vez.
public class ArmazemSessoes
{
    private readonly ConcurrentDictionary<string, SessaoDto> sessoes = new();

    // Guarda a sessão numa gaveta nova e devolve o número dela:
    // 32 bytes aleatórios, impossível de adivinhar.
    public string Criar(SessaoDto sessao)
    {
        var numero = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessoes[numero] = sessao;
        return numero;
    }

    public SessaoDto? Obter(string numero) => sessoes.GetValueOrDefault(numero);

    public void Remover(string numero) => sessoes.TryRemove(numero, out _);

    // Corre em cada pedido HTTP que traz o cookie (ligado no Program.cs, OnValidatePrincipal).
    // O cookie pode ser válido e a gaveta já não existir (o servidor reiniciou, ou o token expirou).
    // Nesse caso o cookie não serve: apaga-se, e o cliente passa a visitante.
    public static async Task ValidarCookieAsync(CookieValidatePrincipalContext contexto)
    {
        var numero = contexto.Principal?.FindFirst(Identidade.ClaimSessao)?.Value;
        var armazem = contexto.HttpContext.RequestServices.GetRequiredService<ArmazemSessoes>();

        if (numero is null || armazem.Obter(numero) is null)
        {
            contexto.RejectPrincipal();
            await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
