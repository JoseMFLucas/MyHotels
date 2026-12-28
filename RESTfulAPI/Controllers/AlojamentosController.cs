using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Endpoints dos alojamentos (2.º friso e página de detalhe da MyHotels).
    /// Leitura: aberta. Escrita: só Admin e Funcionário.
    /// </summary>
    public class AlojamentosController(IAlojamentoService servico) : BaseApiController
    {
        /// <summary>
        /// Lista/pesquisa alojamentos. Todos os filtros são opcionais e combinam-se:
        /// ?texto=suite&amp;categoriaId=1&amp;tipoId=2&amp;precoMax=150&amp;estrelas=4
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<AlojamentoDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterTodos(
            [FromQuery] string? texto,
            [FromQuery] int? categoriaId,
            [FromQuery] int? tipoId,
            [FromQuery] decimal? precoMax,
            [FromQuery] int? estrelas) =>
            Resposta(await servico.ObterTodosAsync(texto, categoriaId, tipoId, precoMax, estrelas));

        /// <summary>Alojamentos de uma categoria (o 1.º friso escolheu o hotel).</summary>
        [HttpGet("por-categoria/{categoriaId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<AlojamentoDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterPorCategoria(int categoriaId) =>
            Resposta(await servico.ObterPorCategoriaAsync(categoriaId));

        /// <summary>Alojamentos de um tipo (sub-categoria, 2.º friso).</summary>
        [HttpGet("por-tipo/{tipoId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<AlojamentoDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterPorTipo(int tipoId) =>
            Resposta(await servico.ObterPorTipoAsync(tipoId));

        /// <summary>
        /// Alojamento em destaque, escolhido aleatoriamente a cada pedido
        /// (ponto 8 do enunciado: mostrar um alojamento em destaque aleatório).
        /// </summary>
        [HttpGet("destaque")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AlojamentoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterDestaque() =>
            Resposta(await servico.ObterDestaqueAsync());

        /// <summary>Características completas de um alojamento.</summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AlojamentoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id) =>
            Resposta(await servico.ObterPorIdAsync(id));

        /// <summary>Cria um alojamento.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(AlojamentoDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] AlojamentoCreateDTO dto)
        {
            var resultado = await servico.CriarAsync(dto);
            return RespostaCriada(resultado, resultado.Sucesso ? $"/api/Alojamentos/{resultado.Valor!.Id}" : null);
        }

        /// <summary>Altera um alojamento.</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(AlojamentoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AlojamentoCreateDTO dto) =>
            Resposta(await servico.AtualizarAsync(id, dto));

        /// <summary>
        /// Liga/desliga um alojamento sem o apagar: ?ativo=true&amp;visivel=false
        /// </summary>
        [HttpPatch("{id:int}/disponibilidade")]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(AlojamentoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AlterarDisponibilidade(int id,
            [FromQuery] bool ativo, [FromQuery] bool visivel) =>
            Resposta(await servico.AlterarDisponibilidadeAsync(id, ativo, visivel));

        /// <summary>Apaga um alojamento (recusado se já tiver reservas).</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Apagar(int id) =>
            RespostaSemConteudo(await servico.ApagarAsync(id));
    }
}
