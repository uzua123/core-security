using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Importacion;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IImportacionService
    {
        Task<Response<ImportacionExcelDto>> ImportarAsync(ImportarExcelRequestDto request, CancellationToken cancellationToken);
    
    
    }
}
