using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Accion;
using TsSecurity.Application.DTOs.Exportar;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IAccionRepository
    {
        Task<PaginatedList<AccionPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<string> GenerarNuevoCodigoAsync(int aplicacionId, CancellationToken cancellationToken);
        Task<int> GenerarNuevoOrdenByRecursoAsync(int recursoId, CancellationToken cancellationToken);


        Task<List<ExportarExcelAccionDto>> GetAccionesExportExcel(int aplicacionId, CancellationToken cancellationToken);


    }
}