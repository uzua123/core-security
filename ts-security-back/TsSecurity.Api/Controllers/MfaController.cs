using Microsoft.AspNetCore.Mvc;
using TsSecurity.Application.DTOs.Mfa;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona la autenticación multifactor (MFA) para usuarios.
    /// </summary>
    [Route("api/mfa")]
    [ApiController]
    public class MfaController : ControllerBase
    {
        private readonly IUsuarioMfaService _mfaService;
        private readonly IUsuarioContextService _usuarioContextService;

        public MfaController(IUsuarioMfaService mfaService,
            IUsuarioContextService usuarioContextService)
        {
            _mfaService = mfaService;
            _usuarioContextService = usuarioContextService;
        }

        /// <summary>
        /// Genera la configuración MFA para el usuario autenticado (código QR, clave secreta).
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Configuración MFA para mostrar en el authenticator.</returns>
        [HttpGet("configurar")]
        public async Task<IActionResult> Configurar(CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            if (usuarioId == 0)
            {
                return Unauthorized();
            }

            var config = await _mfaService.GenerarConfiguracionMfaAsync(usuarioId, cancellationToken);
            return Ok(config);
        }

        /// <summary>
        /// Habilita el MFA para el usuario autenticado usando el código proporcionado.
        /// </summary>
        /// <param name="dto">Código de verificación generado por el authenticator.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado de la habilitación del MFA.</returns>
        [HttpPost("habilitar")]
        public async Task<IActionResult> Habilitar([FromBody] MfaHabilitarRequestDto dto, CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            if (usuarioId == 0)
            {
                return Unauthorized();
            }

            var resultado = await _mfaService.HabilitarMfaAsync(usuarioId, dto.Codigo, cancellationToken);
            return Ok(resultado);
        }

        /// <summary>
        /// Deshabilita el MFA para el usuario autenticado.
        /// </summary>
        /// <param name="dto">Código de verificación actual del authenticator.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado de la deshabilitación del MFA.</returns>
        [HttpPost("deshabilitar")]
        public async Task<IActionResult> Deshabilitar([FromBody] MfaDeshabilitarRequestDto dto, CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            if (usuarioId == 0)
            {
                return Unauthorized();
            }

            var resultado = await _mfaService.DeshabilitarMfaAsync(usuarioId, dto.Codigo, cancellationToken);
            return Ok(resultado);
        }

        /// <summary>
        /// Valida un código MFA sin habilitar ni deshabilitar (para pruebas o verificación).
        /// </summary>
        /// <param name="dto">Código MFA a validar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado de la validación del código.</returns>
        [HttpPost("validar")]
        public async Task<IActionResult> Validar([FromBody] MfaValidarRequestDto dto, CancellationToken cancellationToken)
        {
            var usuarioId = _usuarioContextService.UsuarioId ?? 0;
            if (usuarioId == 0)
            {
                return Unauthorized();
            }

            var result = await _mfaService.ValidarCodigoMfaAsync(usuarioId, dto.Codigo, cancellationToken);
            return Ok(result);
        }
    }
}