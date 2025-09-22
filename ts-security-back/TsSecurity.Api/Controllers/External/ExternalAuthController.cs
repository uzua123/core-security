using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TsSecurity.Application.DTOs.Auth;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers.External
{
    /// <summary>
    /// Controlador para la autenticación externa de usuarios.
    /// Permite iniciar sesión y obtener un token de acceso.
    /// </summary>
    [AllowAnonymous]
    [Route("api/auth")]
    [ApiController]
    public class ExternalAuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de autenticación externa.
        /// </summary>
        /// <param name="authService">Servicio de autenticación.</param>
        public ExternalAuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Permite a un usuario autenticarse mediante sus credenciales.
        /// </summary>
        /// <param name="request">Objeto con las credenciales del usuario (usuario y contraseña).</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>
        /// Devuelve un objeto con el resultado de la autenticación, 
        /// incluyendo el token JWT en caso de éxito.
        /// </returns>
        /// <response code="200">Autenticación exitosa, devuelve el token JWT.</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
        {
            return Ok(await _authService.LoginAsync(request, cancellationToken));
        }
    }
}
