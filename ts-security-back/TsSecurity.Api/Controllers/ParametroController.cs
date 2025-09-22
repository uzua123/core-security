using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones relacionadas con parámetros configurables del sistema.
    /// </summary>
    [Route("api/parametro")]
    [ApiController]
    public class ParametroController : BaseApiController
    {
        private readonly IParametroService _parametroService;

        public ParametroController(IParametroService parametroService)
        {
            _parametroService = parametroService;
        }

        /// <summary>
        /// Obtiene una lista de parámetros hijos filtrados por el código del parámetro padre.
        /// </summary>
        /// <param name="codigoPadre">Código del parámetro padre (ej: TIPO_RECURSO).</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Listado de parámetros asociados al código padre.</returns>
        [HttpGet("select-by-codigo-padre/{codigoPadre}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSelectByCodigoPadre(string codigoPadre, CancellationToken cancellationToken)
        {
            var response = await _parametroService.GetSelectByCodigoPadreAsync(codigoPadre, cancellationToken);
            return Ok(response);
        }
    }
}