using GestaoAlojamentos.Data;
using Microsoft.AspNetCore.Identity;

namespace GestaoAlojamentos.Components.Account
{
    /// <summary>
    /// Devolve o utilizador autenticado atual, para os componentes de conta
    /// não repetirem o mesmo código de Identity.
    /// </summary>
    internal sealed class IdentityUserAccessor(
        UserManager<ApplicationUser> userManager,
        IdentityRedirectManager redirectManager)
    {
        public async Task<ApplicationUser> GetRequiredUserAsync(HttpContext context)
        {
            var utilizador = await userManager.GetUserAsync(context.User);

            if (utilizador is null)
            {
                redirectManager.RedirectToWithStatus(
                    "Account/Login",
                    "Erro: não foi possível carregar o utilizador da sessão.",
                    context);
            }

            return utilizador!;
        }
    }
}
