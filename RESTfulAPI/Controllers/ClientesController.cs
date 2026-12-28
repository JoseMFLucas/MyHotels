using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Registo de Clientes da aplicação pública MyHotels (ponto 8 do enunciado).
    /// Quem se regista fica com o estado "Pendente" até um Funcionário/Admin
    /// o aprovar na Gestão de Alojamentos.
    /// </summary>
    public class ClientesController(IClienteService servico) : BaseApiController
    {
        /// <summary>
        /// Registo de um novo Cliente. Endpoint anónimo: é por aqui que um
        /// visitante passa a ter conta.
        /// </summary>
        [HttpPost("registar")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ClienteDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Registar([FromBody] ClienteRegistoDTO dto)
        {
            var resultado = await servico.RegistarAsync(dto);
            return RespostaCriada(resultado, resultado.Sucesso ? $"/api/Clientes/{resultado.Valor!.Id}" : null);
        }

        /// <summary>Dados públicos de um cliente (nunca a password nem o hash).</summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(ClienteDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Obter(string id) =>
            Resposta(await servico.ObterAsync(id));
    }
}
