using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.RestriccionAcceso;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona las restricciones de acceso por usuario, rol o aplicación.
    /// </summary>
    [Route("api/restriccion-acceso")]
    [ApiController]
    public class RestriccionAccesoController : BaseApiController
    {
        private readonly IRestriccionAccesoService _restriccionAccesoService;

        public RestriccionAccesoController(IRestriccionAccesoService restriccionAccesoService)
        {
            _restriccionAccesoService = restriccionAccesoService;
        }

        /// <summary>
        /// Obtiene una lista paginada de restricciones de acceso con filtros opcionales.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de restricciones de acceso.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] RestriccionAccesoPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _restriccionAccesoService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea una nueva restricción de acceso.
        /// </summary>
        /// <param name="request">Datos de la restricción a crear.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la restricción creada.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] RestriccionAccesoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _restriccionAccesoService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza una restricción de acceso existente.
        /// </summary>
        /// <param name="request">Datos actualizados de la restricción.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la restricción actualizada.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] RestriccionAccesoUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _restriccionAccesoService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de una restricción de acceso por su ID.
        /// </summary>
        /// <param name="id">ID de la restricción.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles de la restricción de acceso.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _restriccionAccesoService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina una restricción de acceso por su ID.
        /// </summary>
        /// <param name="id">ID de la restricción a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la restricción eliminada.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _restriccionAccesoService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}