using Microsoft.AspNetCore.Mvc;
using TsSecurity.Api.Controllers.Base;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Importacion;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Api.Controllers
{
    /// <summary>
    /// Gestiona la importación y exportación de datos en formato Excel.
    /// </summary>
    [Route("api/exportar-importar")]
    [ApiController]
    public class ExportarImportarController : BaseApiController
    {
        private readonly IImportacionService _importacionService;
        private readonly IExportacionService _exportacionService;

        public ExportarImportarController(IImportacionService importacionService,
            IExportacionService exportacionService)
        {
            _importacionService = importacionService;
            _exportacionService = exportacionService;
        }

        /// <summary>
        /// Importa datos desde un archivo Excel.
        /// </summary>
        /// <param name="request">Solicitud con el archivo y tipo de importación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Resultado de la operación de importación.</returns>
        [HttpPost("importar-excel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ImportarExcel([FromForm] ImportarExcelRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _importacionService.ImportarAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Exporta datos a un archivo Excel.
        /// </summary>
        /// <param name="request">Solicitud con los filtros y tipo de exportación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación si es necesario.</param>
        /// <returns>Archivo Excel con los datos solicitados.</returns>
        [HttpPost("exportar-excel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportarExcel([FromForm] ExportarExcelRequestDto request, CancellationToken cancellationToken)
        {
            var response = await _exportacionService.ExportarAsync(request, cancellationToken);
            return Ok(response);
        }
    }
}