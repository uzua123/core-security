using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.UsuarioRol;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona la asignación de roles a usuarios del sistema.
    /// </summary>
    [Route("api/usuario-rol")]
    [ApiController]
    public class UsuarioRolController : BaseApiController
    {
        private readonly IUsuarioRolService _usuarioRolService;

        public UsuarioRolController(IUsuarioRolService usuarioRolService)
        {
            _usuarioRolService = usuarioRolService;
        }

        /// <summary>
        /// Obtiene una lista paginada de asignaciones de roles a usuarios con filtros opcionales.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de asignaciones usuario-rol.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated([FromQuery] UsuarioRolPaginatedRequest request, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Asigna un rol a un usuario.
        /// </summary>
        /// <param name="request">Datos de la asignación (usuarioId, rolId).</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la asignación creada.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save([FromBody] UsuarioRolCreateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza una asignación existente de rol a usuario.
        /// </summary>
        /// <param name="request">Datos actualizados de la asignación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la asignación actualizada.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] UsuarioRolUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de una asignación de rol a usuario por su ID.
        /// </summary>
        /// <param name="id">ID de la asignación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles de la asignación usuario-rol.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina una asignación de rol a usuario por su ID.
        /// </summary>
        /// <param name="id">ID de la asignación a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la asignación eliminada.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}