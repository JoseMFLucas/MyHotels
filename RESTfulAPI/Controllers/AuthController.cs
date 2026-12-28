using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Mappers;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Login que cruza o Identity com o JWT: o SignInManager valida o
    /// utilizador e a password (framework Identity, exigido pelo enunciado),
    /// e no fim devolve-se um token JWT, que é o que os frontends usam.
    /// </summary>
    [AllowAnonymous]
    public class AuthController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ITokenService tokens) : BaseApiController
    {
        /// <summary>Login de Cliente, Funcionário ou Administrador.</summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginRespostaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var utilizador = await userManager.FindByEmailAsync(dto.Email);

            if (utilizador is null)
            {
                return Resposta(Erros.Resultado<LoginRespostaDTO>.Falha(
                    Erros.CodigosErro.DadosInvalidos, "Email ou password incorretos."));
            }

            var resultado = await signInManager.CheckPasswordSignInAsync(
                utilizador, dto.Password, lockoutOnFailure: false);

            if (!resultado.Succeeded)
            {
                return Resposta(Erros.Resultado<LoginRespostaDTO>.Falha(
                    Erros.CodigosErro.DadosInvalidos, "Email ou password incorretos."));
            }

            var roles = await userManager.GetRolesAsync(utilizador);

            // Uma conta sem perfil (a gestão retirou-o) não entra.
            if (roles.Count == 0)
            {
                return Resposta(Erros.Resultado<LoginRespostaDTO>.Falha(
                    Erros.CodigosErro.RegraNegocio,
                    "Esta conta não tem acesso ao MyHotels. Contacte a nossa equipa."));
            }

            // Regra de negócio: um cliente ainda por aprovar não entra.
            if (roles.Contains("Cliente") && !utilizador.EstadoCliente)
            {
                return Resposta(Erros.Resultado<LoginRespostaDTO>.Falha(
                    Erros.CodigosErro.RegraNegocio,
                    "O seu registo ainda está pendente de aprovação pela equipa MyHotels."));
            }

            var (token, expira) = await tokens.CriarAsync(
                utilizador.Id, utilizador.Email!, utilizador.NomeCompleto, roles);

            return Ok(new LoginRespostaDTO
            {
                Token = token,
                Expira = expira,
                UtilizadorId = utilizador.Id,
                NomeCompleto = utilizador.NomeCompleto,
                Email = utilizador.Email!,
                Roles = roles
            });
        }

        /// <summary>Dados do utilizador autenticado (lê o id do token).</summary>
        [HttpGet("eu")]
        [Authorize]
        [ProducesResponseType(typeof(ClienteDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> Eu()
        {
            var id = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var utilizador = id is null ? null : await userManager.FindByIdAsync(id);

            if (utilizador is null)
            {
                return Resposta(Erros.Resultado<ClienteDTO>.Falha(
                    Erros.CodigosErro.NaoEncontrado, "Utilizador não encontrado."));
            }

            return Ok(ClienteMapper.ParaDTO(utilizador));
        }
    }
}
