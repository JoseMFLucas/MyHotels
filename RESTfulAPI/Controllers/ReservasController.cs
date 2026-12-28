using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Endpoints das reservas e dos recibos.
    /// Todas as operações exigem login: um cliente só vê e paga as suas reservas
    /// (o id do cliente sai SEMPRE do token JWT, nunca do corpo do pedido —
    /// caso contrário qualquer pessoa podia ler as reservas de outra).
    /// </summary>
    [Authorize]
    public class ReservasController(IReservaService servico) : BaseApiController
    {
        /// <summary>O id do utilizador autenticado, lido do token.</summary>
        private string UtilizadorId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        /// <summary>Histórico de reservas do cliente autenticado.</summary>
        [HttpGet("minhas")]
        [ProducesResponseType(typeof(List<ReservaDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterMinhas() =>
            Resposta(await servico.ObterDoClienteAsync(UtilizadorId));

        /// <summary>Detalhe de uma reserva do cliente autenticado.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ReservaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var resultado = await servico.ObterPorIdAsync(id);

            if (!resultado.Sucesso)
            {
                return Resposta(resultado);
            }

            // O serviço já valida a posse no pagamento; aqui repetimos a verificação
            // para a leitura não deixar ver reservas alheias.
            if (resultado.Valor!.ClienteId != UtilizadorId && !User.IsInRole("Admin")
                && !User.IsInRole("Funcionario"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new Erros.ErroResposta
                {
                    Codigo = Erros.CodigosErro.NaoAutorizado,
                    Mensagem = "Esta reserva não lhe pertence.",
                    Estado = StatusCodes.Status403Forbidden
                });
            }

            return Ok(resultado.Valor);
        }

        /// <summary>Cria uma reserva para o cliente autenticado.</summary>
        [HttpPost]
        [Authorize(Roles = "Cliente")]
        [ProducesResponseType(typeof(ReservaDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Criar([FromBody] ReservaCreateDTO dto)
        {
            var resultado = await servico.CriarAsync(UtilizadorId, dto);
            return RespostaCriada(resultado, resultado.Sucesso ? $"/api/Reservas/{resultado.Valor!.Id}" : null);
        }

        /// <summary>
        /// Pagamento simulado. O número do cartão não é guardado em lado nenhum:
        /// serve só para validar o formato.
        /// </summary>
        [HttpPost("{id:int}/pagar")]
        [Authorize(Roles = "Cliente")]
        [ProducesResponseType(typeof(ReservaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Pagar(int id, [FromBody] PagamentoDTO dto) =>
            Resposta(await servico.PagarAsync(id, UtilizadorId, dto));

        /// <summary>Recibo da reserva (404 enquanto não estiver paga).</summary>
        [HttpGet("{id:int}/recibo")]
        [ProducesResponseType(typeof(ReciboDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterRecibo(int id) =>
            Resposta(await servico.ObterReciboAsync(id, UtilizadorId));
    }
}
