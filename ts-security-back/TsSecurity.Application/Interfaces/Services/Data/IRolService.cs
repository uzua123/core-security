using TsSecurity.Application.DTOs.Rol;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IRolService
    {
        Task<Response<int>> CreateAsync(RolCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(RolUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<List<SelectItemDto>>> GetAplicacionesAsignadasByRolAsync(int rolId, CancellationToken cancellationToken);
        Task<Response<RolByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<RolPaginatedDto>>> GetPaginatedAsync(RolPaginatedRequest request, CancellationToken cancellationToken);
        Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken);
        Task<Response<List<RolTreeNodeResponseDto>>> GetTreeNodeByEmpresaAsync(int empresaId, CancellationToken cancellationToken);





    }
}
