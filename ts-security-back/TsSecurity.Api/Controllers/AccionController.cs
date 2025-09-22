using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Accion;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Controlador para gestionar acciones del sistema.
    /// </summary>
    [Route("api/accion")]
    [ApiController]
    public class AccionController : BaseApiController
    {
        private readonly IAccionService _accionService;

        public AccionController(IAccionService accionService)
        {
            _accionService = accionService;
        }

        /// <summary>
        /// Obtiene una lista paginada de acciones, con opciones de filtro y ordenamiento.
        /// </summary>
        /// <param name="request">Parámetros de búsqueda, filtrado y paginación.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>Lista paginada de acciones.</returns>
        /// <response code="200">Lista obtenida correctamente.</response>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] AccionPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _accionService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea una nueva acción en el sistema.
        /// </summary>
        /// <param name="request">Objeto con los datos necesarios para registrar la acción.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>ID de la acción creada.</returns>
        /// <response code="200">Acción creada exitosamente.</response>
        [HttpPost]
        //[HasPermission("create", "accion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] AccionCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _accionService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza los datos de una acción existente.
        /// </summary>
        /// <param name="request">Datos actualizados de la acción.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>ID de la acción actualizada.</returns>
        /// <response code="200">Acción actualizada correctamente.</response>
        [HttpPut]
        //[HasPermission("edit", "accion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] AccionUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _accionService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de una acción por su identificador único.
        /// </summary>
        /// <param name="id">ID de la acción.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>Detalles completos de la acción.</returns>
        /// <response code="200">Acción encontrada correctamente.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _accionService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina una acción del sistema por su identificador único.
        /// </summary>
        /// <param name="id">ID de la acción a eliminar.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>ID de la acción eliminada.</returns>
        /// <response code="200">Acción eliminada correctamente.</response>
        [HttpDelete("{id}")]
        //[HasPermission("delete", "accion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _accionService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}