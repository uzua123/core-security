using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona los recursos del sistema (menús, formularios, botones).
    /// </summary>
    [Route("api/recurso")]
    [ApiController]
    public class RecursoController : BaseApiController
    {
        private readonly IRecursoService _recursoService;

        public RecursoController(IRecursoService recursoService)
        {
            _recursoService = recursoService;
        }

        /// <summary>
        /// Obtiene una lista paginada de recursos con filtros y ordenamiento.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de recursos.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] RecursoPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _recursoService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea un nuevo recurso (menú, formulario, botón).
        /// </summary>
        /// <param name="request">Datos del recurso a crear.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del recurso creado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] RecursoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _recursoService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza un recurso existente.
        /// </summary>
        /// <param name="request">Datos actualizados del recurso.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del recurso actualizado.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] RecursoUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _recursoService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de un recurso por su ID.
        /// </summary>
        /// <param name="id">ID del recurso.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles completos del recurso.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _recursoService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina un recurso por su ID.
        /// </summary>
        /// <param name="id">ID del recurso a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del recurso eliminado.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _recursoService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene una lista de recursos para uso en controles desplegables, filtrados por aplicación.
        /// </summary>
        /// <param name="idAplicacion">ID de la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de recursos (ID y nombre).</returns>
        [HttpGet("select-by-aplicacion/{idAplicacion}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSelectByAplicacion(int idAplicacion, CancellationToken cancellationToken)
        {
            var response = await _recursoService.GetSelectByAplicacionAsync(idAplicacion, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la estructura jerárquica de recursos y acciones, útil para árboles de configuración.
        /// </summary>
        /// <param name="idAplicacion">ID de la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista en formato de árbol con recursos y sus acciones.</returns>
        [HttpGet("acciones-treenode-by-aplicacion/{idAplicacion}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRecursoAccionesTreeNodeByAplicacion(int idAplicacion, CancellationToken cancellationToken)
        {
            var response = await _recursoService.GetAccionesTreeNodeByAplicacionAsync(idAplicacion, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la estructura jerárquica de recursos (menús anidados), útil para navegación.
        /// </summary>
        /// <param name="idAplicacion">ID de la aplicación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de recursos en formato de árbol.</returns>
        [HttpGet("recurso-treenode-by-aplicacion/{idAplicacion}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRecursoTreeNodeByAplicacion(int idAplicacion, CancellationToken cancellationToken)
        {
            var response = await _recursoService.GetTreeNodeByAplicacionAsync(idAplicacion, cancellationToken);
            return Ok(response);
        }
    }
}