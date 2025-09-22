using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona las aplicaciones del sistema (ej: ERP, CRM, Portal).
    /// </summary>
    [Route("api/aplicacion")]
    [ApiController]
    public class AplicacionController : BaseApiController
    {
        private readonly IAplicacionService _aplicacionService;

        public AplicacionController(IAplicacionService aplicacionService)
        {
            _aplicacionService = aplicacionService;
        }

        /// <summary>
        /// Obtiene una lista paginada de aplicaciones con filtros opcionales.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de aplicaciones.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated(
            [FromQuery] AplicacionPaginatedRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea una nueva aplicación.
        /// </summary>
        /// <param name="request">Datos necesarios para crear la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la aplicación creada.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save(
            [FromBody] AplicacionCreateRequestDto request,
            CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza una aplicación existente.
        /// </summary>
        /// <param name="request">Datos actualizados de la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la aplicación actualizada.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(
            [FromBody] AplicacionUpdateRequestDto request,
            CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de una aplicación por su ID.
        /// </summary>
        /// <param name="id">Identificador único de la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles completos de la aplicación.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina una aplicación por su ID (borrado lógico).
        /// </summary>
        /// <param name="id">Identificador único de la aplicación a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la aplicación eliminada.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}