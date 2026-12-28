using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Erros;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Base de todos os controllers. Tem um só trabalho: traduzir o Resultado
    /// que o Service devolve no status code HTTP certo (ficha 6, secção 3.x).
    ///
    ///   Resultado com sucesso        -> 200 OK / 201 Created
    ///   NAO_ENCONTRADO               -> 404
    ///   DADOS_INVALIDOS              -> 400
    ///   CONFLITO / SEM_STOCK         -> 409
    ///   NAO_AUTORIZADO               -> 403
    ///   REGRA_NEGOCIO                -> 422
    ///   ERRO_INTERNO                 -> 500
    ///
    /// O corpo de erro é sempre o mesmo: <see cref="ErroResposta"/>.
    /// Assim a app cliente trata qualquer erro da mesma maneira.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult Resposta<T>(Resultado<T> resultado)
        {
            if (resultado.Sucesso)
            {
                return Ok(resultado.Valor);
            }

            return RespostaErro(resultado.Codigo!, resultado.Mensagem!);
        }

        protected IActionResult RespostaCriada<T>(Resultado<T> resultado, string? rota = null)
        {
            if (!resultado.Sucesso)
            {
                return RespostaErro(resultado.Codigo!, resultado.Mensagem!);
            }

            if (rota is not null)
            {
                return Created(rota, resultado.Valor);
            }

            return StatusCode(StatusCodes.Status201Created, resultado.Valor);
        }

        protected IActionResult RespostaSemConteudo<T>(Resultado<T> resultado)
        {
            if (!resultado.Sucesso)
            {
                return RespostaErro(resultado.Codigo!, resultado.Mensagem!);
            }

            return NoContent();
        }

        private IActionResult RespostaErro(string codigo, string mensagem)
        {
            var (estado, titulo) = codigo switch
            {
                CodigosErro.NaoEncontrado => (StatusCodes.Status404NotFound, "Não encontrado"),
                CodigosErro.DadosInvalidos => (StatusCodes.Status400BadRequest, "Dados inválidos"),
                CodigosErro.Conflito => (StatusCodes.Status409Conflict, "Conflito"),
                CodigosErro.SemStock => (StatusCodes.Status409Conflict, "Sem stock"),
                CodigosErro.NaoAutorizado => (StatusCodes.Status403Forbidden, "Não autorizado"),
                CodigosErro.RegraNegocio => (StatusCodes.Status422UnprocessableEntity, "Regra de negócio"),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno")
            };

            return StatusCode(estado, new ErroResposta
            {
                Codigo = codigo,
                Mensagem = mensagem,
                Estado = estado,
                Detalhe = titulo
            });
        }
    }
}
