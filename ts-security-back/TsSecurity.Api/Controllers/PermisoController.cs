using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Permiso;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona los permisos de acceso a recursos y acciones por rol.
    /// </summary>
    [Route("api/permiso")]
    [ApiController]
    public class PermisoController : BaseApiController
    {
        private readonly IPermisoService _permisoService;

        public PermisoController(IPermisoService permisoService)
        {
            _permisoService = permisoService;
        }

        /// <summary>
        /// Crea o actualiza los permisos asociados a un rol y recurso.
        /// </summary>
        /// <param name="request">Datos del permiso a crear o actualizar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del permiso registrado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] PermisoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _permisoService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los roles que tienen asignado un permiso para una acción específica.
        /// </summary>
        /// <param name="accionId">ID de la acción.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Listado de roles con acceso a la acción.</returns>
        [HttpGet("roles-by-accion/{accionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByAccionId(int accionId, CancellationToken cancellationToken)
        {
            var response = await _permisoService.GetByAccionIdAsync(accionId, cancellationToken);
            return Ok(response);
        }
    }
}