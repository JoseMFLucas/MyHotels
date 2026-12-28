using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers
{
    /// <summary>
    /// Listas de apoio para preencher as caixas de escolha do frontend:
    /// os tipos de alojamento (2.º friso) e os modos de disponibilização (filtros).
    /// Leitura aberta, porque o catálogo é público.
    /// </summary>
    [Route("api/lookups")]
    [AllowAnonymous]
    public class LookupsController(ILookupsService servico) : BaseApiController
    {
        /// <summary>Tipos de alojamento (Quarto Duplo, Suite, T2, ...).</summary>
        [HttpGet("tipos")]
        [ProducesResponseType(typeof(List<TipoAlojamentoDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterTipos() =>
            Resposta(await servico.ObterTiposAsync());

        /// <summary>Modos de disponibilização com o respetivo desconto.</summary>
        [HttpGet("modos")]
        [ProducesResponseType(typeof(List<ModoDisponibilizacaoDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterModos() =>
            Resposta(await servico.ObterModosAsync());
    }
}
