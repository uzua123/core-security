using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Proporciona datos para el dashboard de administración.
    /// </summary>
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : BaseApiController
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Obtiene el resumen general del sistema.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Indicadores clave: empresas, aplicaciones, usuarios, roles.</returns>
        [HttpGet("resumen")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetResumen(CancellationToken cancellationToken)
        {
            var response = await _dashboardService.GetResumenAsync(cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la cantidad mensual de usuarios activos del último año.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Serie temporal de usuarios activos por mes.</returns>
        [HttpGet("usuarios-activos-por-mes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsuariosActivosAnual(CancellationToken cancellationToken)
        {
            var response = await _dashboardService.GetUsuariosActivosAnualAsync(cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene el porcentaje de uso de cada aplicación.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de aplicaciones con su porcentaje de acceso relativo.</returns>
        [HttpGet("porcentaje-uso-aplicaciones")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPorcentajeUsoAplicacion(CancellationToken cancellationToken)
        {
            var response = await _dashboardService.GetPorcentajeUsoAplicacionAsync(cancellationToken);
            return Ok(response);
        }
    }
}