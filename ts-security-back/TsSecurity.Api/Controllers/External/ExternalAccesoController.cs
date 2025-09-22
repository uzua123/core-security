using Microsoft.AspNetCore.Mvc;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Acceso;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers.External
{
    /// <summary>
    /// API para que sistemas externos consulten los permisos de acceso de un usuario autenticado.
    /// </summary>
    [Route("api/acceso")]
    [ApiController]
    public class ExternalAccesoController : ControllerBase
    {
        private readonly IAccesoService _accessService;
        private readonly IUsuarioContextService _usuarioContextService;

        public ExternalAccesoController(IAccesoService accessService, IUsuarioContextService usuarioContextService)
        {
            _accessService = accessService;
            _usuarioContextService = usuarioContextService;
        }

        /// <summary>
        /// Obtiene la estructura de permisos (menús, recursos, acciones) para una empresa y aplicación.
        /// </summary>
        /// <remarks>
        /// Este endpoint devuelve la jerarquía completa de permisos asignados al rol del usuario actual.
        /// 
        /// ### Flujo típico:
        /// 1. El cliente envía `codigoEmpresa` y `codigoAplicacion`.
        /// 2. La API valida que el usuario esté autenticado y tenga rol.
        /// 3. Se devuelven los recursos accesibles (anidados, con acciones).
        /// 
        /// ### Notas:
        /// - Requiere autenticación JWT con `UsuarioId` y `RolId` en el contexto.
        /// - No se permite acceso anónimo.
        /// </remarks>
        /// <param name="request">
        /// Objeto con los identificadores de empresa y aplicación.
        /// Ejemplo: `{ "codigoEmpresa": "000001", "codigoAplicacion": "000002" }`
        /// </param>
        /// <param name="cancellationToken">Token de cancelación estándar.</param>
        /// <returns>
        /// Respuesta estándar con `data` conteniendo la estructura jerárquica de permisos.
        /// </returns>
        /// <response code="200">Operación exitosa. Devuelve la estructura de permisos.</response>
        /// <response code="401">No autorizado: falta autenticación.</response>
        [HttpPost("permisos")]
        [ProducesResponseType(typeof(Response<IEnumerable<AccesoPermisosResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPermisos([FromBody] AccesoPermisoRequest request, CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            var rolId = _usuarioContextService.RolId ?? 0;
            if (usuarioId == 0)
            {
                return Unauthorized(Response<List<AccesoPermisosResponse>>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED));
            }

            var permisos = await _accessService.PermisosAsync(request, rolId, cancellationToken);
            return Ok(permisos);
        }
    }
}