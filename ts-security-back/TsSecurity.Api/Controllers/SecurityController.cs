using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Security;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona operaciones de seguridad: autenticación, recuperación de contraseña, menús y autorización.
    /// </summary>
    [AllowAnonymous]
    [Route("api/security")]
    [ApiController]
    public class SecurityController : BaseApiController
    {
        private readonly ISecurityService _securityService;
        private readonly IUsuarioContextService _usuarioContextService;

        public SecurityController(ISecurityService securityService,
            IUsuarioContextService usuarioContextService)
        {
            _securityService = securityService;
            _usuarioContextService = usuarioContextService;
        }

        /// <summary>
        /// Inicia sesión con credenciales de usuario.
        /// </summary>
        /// <param name="request">Credenciales: nombre de usuario y contraseña.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Token JWT y datos del usuario autenticado.</returns>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] SecurityLoginRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _securityService.LoginAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene el menú estructurado asignado a un rol.
        /// </summary>
        /// <param name="idRol">ID del rol del cual obtener el menú.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Menú jerárquico de recursos y subrecursos.</returns>
        [HttpGet("menu/{idRol}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMenuByPerfil(int idRol, CancellationToken cancellationToken)
        {
            var response = await _securityService.GetMenuByRolAsync(idRol, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Solicita el restablecimiento de contraseña mediante correo electrónico.
        /// </summary>
        /// <param name="request">Correo electrónico del usuario.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Confirmación de envío del código de recuperación.</returns>
        [HttpPost("solicitar-recuperacion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _securityService.ForgotPasswordAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Restablece la contraseña del usuario usando un token válido.
        /// </summary>
        /// <param name="request">Token de recuperación y nueva contraseña.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado del restablecimiento.</returns>
        [HttpPost("restablecer-contrasenia")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _securityService.ResetPasswordAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene las acciones permitidas para un recurso específico.
        /// </summary>
        /// <param name="request">Solicitud con la ruta o código del recurso.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de acciones autorizadas (crear, editar, eliminar, etc.).</returns>
        [HttpPost("acciones-by-recurso")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAccionesByRecurso([FromBody] AccionesByRecursoRequest request, CancellationToken cancellationToken)
        {
            var response = await _securityService.GetAccionesByRecurso(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Cierra la sesión del usuario actual.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Confirmación de cierre de sesión.</returns>
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            var nombreUsuario = _usuarioContextService.NombreUsuario ?? string.Empty;
            if (usuarioId == 0 || string.IsNullOrEmpty(nombreUsuario))
            {
                return Unauthorized();
            }

            var response = await _securityService.LogoutAsync(usuarioId, nombreUsuario, cancellationToken);
            return Ok(response);
        }
    }
}