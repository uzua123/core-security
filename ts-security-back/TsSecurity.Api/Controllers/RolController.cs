using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Rol;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona los roles del sistema, incluyendo su estructura jerárquica y asignaciones.
    /// </summary>
    [Route("api/rol")]
    [ApiController]
    public class RolController : BaseApiController
    {
        private readonly IRolService _rolService;

        public RolController(IRolService rolService)
        {
            _rolService = rolService;
        }

        /// <summary>
        /// Obtiene una lista paginada de roles con filtros y ordenamiento.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de roles.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] RolPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _rolService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea un nuevo rol en el sistema.
        /// </summary>
        /// <param name="request">Datos del rol a crear.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del rol creado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] RolCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _rolService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza un rol existente.
        /// </summary>
        /// <param name="request">Datos actualizados del rol.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del rol actualizado.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] RolUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _rolService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de un rol por su ID.
        /// </summary>
        /// <param name="id">ID del rol.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles completos del rol.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _rolService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina un rol por su ID.
        /// </summary>
        /// <param name="id">ID del rol a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del rol eliminado.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _rolService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la estructura jerárquica de roles por empresa.
        /// </summary>
        /// <param name="idEmpresa">ID de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de roles en formato de árbol.</returns>
        [HttpGet("treenode-by-empresa/{idEmpresa}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTreeNodeByEmpresa(int idEmpresa, CancellationToken cancellationToken)
        {
            var response = await _rolService.GetTreeNodeByEmpresaAsync(idEmpresa, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene las aplicaciones asignadas a un rol específico.
        /// </summary>
        /// <param name="idRol">ID del rol.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de aplicaciones con permisos asignados al rol.</returns>
        [HttpGet("{idRol}/aplicaciones-asignadas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAplicacionesAsignadas(int idRol, CancellationToken cancellationToken)
        {
            var response = await _rolService.GetAplicacionesAsignadasByRolAsync(idRol, cancellationToken);
            return Ok(response);
        }
    }
}