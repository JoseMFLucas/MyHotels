using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Endpoints das categorias (1.º friso da MyHotels).
    /// Leitura: aberta (o utilizador anónimo vê o catálogo).
    /// Escrita: só Admin e Funcionário.
    /// </summary>
    public class CategoriasController(ICategoriaService servico) : BaseApiController
    {
        /// <summary>Lista todas as categorias com o número de alojamentos de cada uma.</summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<CategoriaDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterTodas() =>
            Resposta(await servico.ObterTodasAsync());

        /// <summary>Devolve uma categoria pelo id.</summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id) =>
            Resposta(await servico.ObterPorIdAsync(id));

        /// <summary>Cria uma categoria. Exclusivo de Admin e Funcionário.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Criar([FromBody] CategoriaCreateDTO dto)
        {
            var resultado = await servico.CriarAsync(dto);
            return RespostaCriada(resultado, resultado.Sucesso ? $"/api/Categorias/{resultado.Valor!.Id}" : null);
        }

        /// <summary>Altera uma categoria.</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Funcionario")]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] CategoriaCreateDTO dto) =>
            Resposta(await servico.AtualizarAsync(id, dto));

        /// <summary>Apaga uma categoria (recusado se ainda tiver alojamentos).</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Erros.ErroResposta), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Apagar(int id) =>
            RespostaSemConteudo(await servico.ApagarAsync(id));
    }
}
