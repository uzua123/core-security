using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.DTOs.Exportar;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IAplicacionRepository
    {
        Task<PaginatedList<AplicacionPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<ExcelDatoGeneralDto?> GetDatosParaExcelAsync(int empresaId, int aplicacionId, CancellationToken cancellationToken);

        Task<string> GenerarNuevoCodigoPorEmpresaAsync(int empresaId, CancellationToken cancellationToken);




    }
}
