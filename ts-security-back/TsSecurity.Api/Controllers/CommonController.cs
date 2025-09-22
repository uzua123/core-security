using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Proporciona datos comunes para listas desplegables (combos/selects).
    /// </summary>
    [AllowAnonymous]
    [Route("api/common")]
    [ApiController]
    public class CommonController : BaseApiController
    {
        private readonly IEmpresaService _empresaService;
        private readonly IAplicacionService _aplicacionService;
        private readonly IRolService _rolService;
        private readonly IUsuarioService _usuarioService;

        public CommonController(
            IEmpresaService empresaService,
            IAplicacionService aplicacionService,
            IRolService rolService,
            IUsuarioService usuarioService)
        {
            _empresaService = empresaService;
            _aplicacionService = aplicacionService;
            _rolService = rolService;
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Obtiene la lista de empresas para uso en controles desplegables.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de ítems con ID y nombre de empresas.</returns>
        [HttpGet("empresas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEmpresasItem(CancellationToken cancellationToken)
        {
            var response = await _empresaService.GetSelectItemsAsync(cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene las aplicaciones asociadas a una empresa específica.
        /// </summary>
        /// <param name="id">ID de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de aplicaciones disponibles para la empresa.</returns>
        [HttpGet("aplicaciones-by-empresa/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAplicacionesByEmpresa(int id, CancellationToken cancellationToken)
        {
            var response = await _aplicacionService.GetSelectItemsByEmpresaAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los roles asociados a una empresa específica.
        /// </summary>
        /// <param name="id">ID de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de roles disponibles para la empresa.</returns>
        [HttpGet("roles-by-empresa/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRolesByEmpresa(int id, CancellationToken cancellationToken)
        {
            var response = await _rolService.GetSelectItemsByEmpresaAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los usuarios activos asociados a una empresa específica.
        /// </summary>
        /// <param name="idEmpresa">ID de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista de usuarios disponibles para la empresa.</returns>
        [HttpGet("usuarios-by-empresa/{idEmpresa}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsuariosByEmpresa(int idEmpresa, CancellationToken cancellationToken)
        {
            var response = await _usuarioService.GetSelectItemsByEmpresaAsync(idEmpresa, cancellationToken);
            return Ok(response);
        }
    }
}