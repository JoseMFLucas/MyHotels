using System.Security.Claims;
using GestaoAlojamentos.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GestaoAlojamentos.Components.Account
{
    /// <summary>
    /// Revalida o utilizador autenticado de 30 em 30 minutos. Se a conta for
    /// apagada ou bloqueada durante a sessão, o Blazor volta a perguntar ao
    /// Identity e o utilizador é desligado, em vez de ficar com uma sessão antiga.
    /// </summary>
    internal sealed class IdentityRevalidatingAuthenticationStateProvider(
        ILoggerFactory loggerFactory,
        IServiceScopeFactory scopeFactory,
        IOptions<IdentityOptions> options)
        : RevalidatingServerAuthenticationStateProvider(loggerFactory)
    {
        protected override TimeSpan RevalidationInterval => TimeSpan.FromMinutes(30);

        protected override async Task<bool> ValidateAuthenticationStateAsync(
            AuthenticationState authenticationState, CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            return await ValidateSecurityStampAsync(userManager, authenticationState.User);
        }

        private async Task<bool> ValidateSecurityStampAsync(
            UserManager<ApplicationUser> userManager, ClaimsPrincipal principal)
        {
            var utilizador = await userManager.GetUserAsync(principal);

            if (utilizador is null)
            {
                return false;
            }

            if (!userManager.SupportsUserSecurityStamp)
            {
                return true;
            }

            var carimboAtual = principal.FindFirst(
                options.Value.ClaimsIdentity.SecurityStampClaimType)?.Value;
            var carimboUtilizador = await userManager.GetSecurityStampAsync(utilizador);

            return carimboAtual == carimboUtilizador;
        }
    }
}
