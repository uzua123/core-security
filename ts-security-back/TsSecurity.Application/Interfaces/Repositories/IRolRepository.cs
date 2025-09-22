using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Rol;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IRolRepository
    {
        Task<PaginatedList<RolPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<List<RolTreeNodeByEmpresaDto>> GetTreeNodeByEmpresa(int idEmpresa, CancellationToken cancellationToken);

        Task<List<SelectItemDto>> GetAplicacionAsignadasById(int rolId, CancellationToken cancellationToken);

        Task<string> GenerarNuevoCodigoAsync(int empresaId, CancellationToken cancellationToken);



        Task<List<ExportarExcelRolDto>> GetRolesExportExcel(int empresaId, CancellationToken cancellationToken);
    }
}