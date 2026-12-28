using System.Security.Claims;
using GestaoAlojamentos.Data;
using GestaoAlojamentos.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoAlojamentos.Services
{
    /// <summary>
    /// As regras estão aqui e não só nas páginas: esconder um botão não chega
    /// para proteger, é preciso confirmar sempre quem está a pedir.
    /// </summary>
    public class UtilizadoresService(
        IServiceScopeFactory fabricaScopes,
        AuthenticationStateProvider autenticacao) : IUtilizadoresService
    {
        public async Task<HashSet<string>> IdsComPerfilAsync(string perfil)
        {
            await using var scope = fabricaScopes.CreateAsyncScope();
            var gestor = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            return (await gestor.GetUsersInRoleAsync(perfil)).Select(u => u.Id).ToHashSet();
        }

        public async Task<string?> MudaPerfilAsync(string utilizadorId, string perfil, bool atribuir)
        {
            if (await RecusaAsync(utilizadorId, perfil) is string recusa)
            {
                return recusa;
            }

            // Um scope por operação: o UserManager guarda dados em memória e, num
            // circuito Blazor que fica aberto muito tempo, ficariam desatualizados.
            await using var scope = fabricaScopes.CreateAsyncScope();
            var gestor = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var utilizador = await gestor.FindByIdAsync(utilizadorId);

            if (utilizador is null)
            {
                return "Este utilizador já não existe.";
            }

            // O perfil de administrador não se mexe por aqui.
            if (await gestor.IsInRoleAsync(utilizador, "Admin"))
            {
                return "O perfil de um administrador não pode ser alterado aqui.";
            }

            var resultado = atribuir
                ? await gestor.AddToRoleAsync(utilizador, perfil)
                : await gestor.RemoveFromRoleAsync(utilizador, perfil);

            return resultado.Succeeded ? await TerminaSessoesAsync(gestor, utilizador) : Erros(resultado);
        }

        public async Task<string?> MudaBloqueioAsync(string utilizadorId, bool bloquear)
        {
            if (await RecusaAsync(utilizadorId, "Funcionario") is string recusa)
            {
                return recusa;
            }

            await using var scope = fabricaScopes.CreateAsyncScope();
            var gestor = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var utilizador = await gestor.FindByIdAsync(utilizadorId);

            if (utilizador is null)
            {
                return "Este utilizador já não existe.";
            }

            if (await gestor.IsInRoleAsync(utilizador, "Admin"))
            {
                return "Um administrador não pode ser desativado aqui.";
            }

            // O bloqueio é o do Identity (LockoutEnd): o login recusa quem está bloqueado.
            await gestor.SetLockoutEnabledAsync(utilizador, true);
            var resultado = await gestor.SetLockoutEndDateAsync(utilizador,
                bloquear ? DateTimeOffset.MaxValue : null);

            return resultado.Succeeded ? await TerminaSessoesAsync(gestor, utilizador) : Erros(resultado);
        }

        // Quem está a pedir tem autorização? Devolve o motivo da recusa, ou null.
        private async Task<string?> RecusaAsync(string utilizadorId, string perfil)
        {
            var eu = (await autenticacao.GetAuthenticationStateAsync()).User;

            if (eu.FindFirstValue(ClaimTypes.NameIdentifier) == utilizadorId)
            {
                return "Não pode alterar o seu próprio registo.";
            }

            return perfil switch
            {
                "Funcionario" when eu.IsInRole("Admin") => null,
                "Cliente" when eu.IsInRole("Admin") || eu.IsInRole("Funcionario") => null,
                _ => "Não tem autorização para gerir este perfil."
            };
        }

        // Muda o "carimbo de segurança": as sessões abertas desse utilizador deixam de
        // ser válidas na próxima verificação (até 30 minutos).
        private static async Task<string?> TerminaSessoesAsync(
            UserManager<ApplicationUser> gestor, ApplicationUser utilizador)
        {
            await gestor.UpdateSecurityStampAsync(utilizador);
            return null;
        }

        private static string Erros(IdentityResult resultado) =>
            string.Join(" ", resultado.Errors.Select(e => e.Description));
    }
}
