using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Empresa;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona las empresas del sistema.
    /// </summary>
    [Route("api/empresa")]
    [ApiController]
    public class EmpresaController : BaseApiController
    {
        private readonly IEmpresaService _empresaService;

        public EmpresaController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        /// <summary>
        /// Obtiene una lista paginada de empresas con filtros opcionales.
        /// </summary>
        /// <param name="request">Parámetros de paginación y filtro.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Lista paginada de empresas.</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaginated(
            [FromQuery] EmpresaPaginatedRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _empresaService.GetPaginatedAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Crea una nueva empresa.
        /// </summary>
        /// <param name="request">Datos necesarios para crear la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la empresa creada.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Save(
            [FromBody] EmpresaCreateRequestDto request,
            CancellationToken cancellationToken)
        {
            var response = await _empresaService.CreateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Actualiza una empresa existente.
        /// </summary>
        /// <param name="request">Datos actualizados de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la empresa actualizada.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(
            [FromBody] EmpresaUpdateRequestDto request,
            CancellationToken cancellationToken)
        {
            var response = await _empresaService.UpdateAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene los detalles de una empresa por su ID.
        /// </summary>
        /// <param name="id">Identificador único de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Detalles completos de la empresa solicitada.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _empresaService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Elimina una empresa por su ID (borrado lógico).
        /// </summary>
        /// <param name="id">Identificador único de la empresa a eliminar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>ID de la empresa eliminada.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _empresaService.DeleteAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}