using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Recurso;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IRecursoRepository
    {
        Task<PaginatedList<RecursoPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<List<RecursoByAplicacionDto>> GetRecursoByAplicacion(int idAplicacion, CancellationToken cancellationToken);
        Task<List<RecursoAccionesTreeNodeByAplicacionDto>> GetRecursoAccionesByAplicacion2(int idAplicacion, CancellationToken cancellationToken);
        
        Task<RecursoByIdDto> GetById(int id, CancellationToken cancellationToken);
        Task<List<SelectItemDto>> GetSelectByAplicacion(int aplicacionId, CancellationToken cancellationToken);

        Task<string> GenerarNuevoCodigoPorAplicacionAsync(int aplicacionId, CancellationToken cancellationToken);
        Task<int> GenerarNuevoOrdenByPadreYAplicacionAsync(int? recursoPadreId, int aplicacionId, CancellationToken cancellationToken);
        Task<List<RecursoTreeNodeByAplicacionDto>> GetRecursoTreeNodeByAplicacion(int idAplicacion, CancellationToken cancellationToken);
        Task<List<RecursoMenuByRolDto>> GetRecursosMenuPermitidosPorRolAsync(int rolId);
        Task<List<ExportarExcelRecursoDto>> GetRecursosExportExcel(int aplicacionId, CancellationToken cancellationToken);

        Task<List<RecursoByRolExternalDto>> GetRecursosPermitidosPorRolAsync(int aplicacionId, int rolId, CancellationToken cancellationToken);


    }
}
