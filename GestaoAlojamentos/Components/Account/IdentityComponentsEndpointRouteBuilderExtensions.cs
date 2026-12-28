using GestaoAlojamentos.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Microsoft.AspNetCore.Routing
{
    /// <summary>
    /// Endpoints de conta que correm fora dos componentes Razor: logout,
    /// login e registo por POST de formulário. O Program.cs chama
    /// MapAdditionalIdentityEndpoints() e é isto que fica mapeado em /Account.
    /// </summary>
    /// 

    public static class IdentityComponentsEndpointRouteBuilderExtensions
    {
        private static string CaminhoLocal(string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl))
            {
                return "/";
            }

            // Fica só com o caminho, deitando fora esquema e host.
            if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var absoluto))
            {
                return absoluto.PathAndQuery;
            }

            return returnUrl.StartsWith('/') ? returnUrl : "/" + returnUrl;
        }


        public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(
            this IEndpointRouteBuilder endpoints)
        {
            var grupo = endpoints.MapGroup("/Account");

            grupo.MapPost("/Logout", async (
                SignInManager<ApplicationUser> signInManager,
                [FromForm] string returnUrl) =>
            {
                await signInManager.SignOutAsync();
                return Results.LocalRedirect(CaminhoLocal(returnUrl));
            }).DisableAntiforgery();

           
            grupo.MapPost("/Login", async (
                SignInManager<ApplicationUser> signInManager,
                UserManager<ApplicationUser> userManager,
                [FromForm] string email,
                [FromForm] string password,
                [FromForm] bool ? rememberMe,
                [FromForm] string returnUrl) =>
            {
                // Só entram Administradores e Funcionários (enunciado, 8.B).
                // Password certa mas sem um destes perfis: não se cria a sessão.
                var utilizador = await userManager.FindByEmailAsync(email);

                if (utilizador is not null
                    && await userManager.CheckPasswordAsync(utilizador, password)
                    && !await userManager.IsInRoleAsync(utilizador, "Admin")
                    && !await userManager.IsInRoleAsync(utilizador, "Funcionario"))
                {
                    return Results.Redirect("/Account/Login?erro=2");
                }

                var resultado = await signInManager.PasswordSignInAsync(
        email, password, rememberMe ?? false, lockoutOnFailure: false);

                if (!resultado.Succeeded)
                {
                    return Results.Redirect("/Account/Login?erro=1&returnUrl=" + Uri.EscapeDataString(returnUrl));

                }

                return Results.LocalRedirect(CaminhoLocal(returnUrl));

            }).DisableAntiforgery();

            grupo.MapPost("/Register", async (
                [FromForm] string email,
                [FromForm] string password,
                [FromForm] string nomeCompleto,
                UserManager<ApplicationUser> userManager) =>
            {
                var utilizador = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    NomeCompleto = nomeCompleto,
                    EmailConfirmed = true,
                    EstadoCliente = true,
                    DataRegisto = DateTime.Now
                };

                var resultado = await userManager.CreateAsync(utilizador, password);

                if (resultado.Succeeded)
                {
                    // A conta nasce SEM perfil: só um Administrador pode atribuir o perfil
                    // Funcionário (página Funcionários). Por isso também não se inicia sessão.
                    return Results.Redirect("/Account/Login?registo=1");
                }

                return Results.Redirect("/Account/Register?erro=1");

            }).DisableAntiforgery();

            return grupo;
        }
    }
}
