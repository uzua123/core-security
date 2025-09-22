using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Usuario;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona la administración de usuarios: creación, edición, listado y notificaciones.
    /// </summary>
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Obtiene una lista paginada de usuarios con filtros y ordenamiento.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de usuarios.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] UsuarioPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea un nuevo usuario en el sistema.
        /// </summary>
        /// <param name="request">Datos del usuario a crear.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del usuario creado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] UsuarioCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        /// <param name="request">Datos actualizados del usuario.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del usuario actualizado.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] UsuarioUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de un usuario por su ID.
        /// </summary>
        /// <param name="id">ID del usuario.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles completos del usuario.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina un usuario por su ID (borrado lógico).
        /// </summary>
        /// <param name="id">ID del usuario a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID del usuario eliminado.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Envía un correo de bienvenida al usuario.
        /// </summary>
        /// <param name="request">Datos del usuario para enviar el correo.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado del envío del correo.</returns>
        [HttpPost("enviar-correo-bienvenida")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> EnviarCorreoBienvenida([FromBody] UsuarioCorreoBienvenidaRequest request, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.EnviarCorreoBienvenidaAsync(request, cancellationToken);
            return Ok(response);
        }
    }
}