using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Exportar;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IExportacionService
    {
        Task<Response<ExportarExcelDto>> ExportarAsync(ExportarExcelRequestDto request, CancellationToken cancellationToken);
    }
}
