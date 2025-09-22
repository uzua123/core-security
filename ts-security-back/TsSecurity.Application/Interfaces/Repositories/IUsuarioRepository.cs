using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Usuario;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<PaginatedList<UsuarioPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<List<SelectItemDto>> GetSelectByEmpresa(int idEmpresa, CancellationToken cancellationToken);

        Task<List<ExportarExcelUsuarioDto>> GetUsuariosExportExcel(int empresaId, CancellationToken cancellationToken);
    }
}