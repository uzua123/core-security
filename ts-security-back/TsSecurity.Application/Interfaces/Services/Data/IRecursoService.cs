using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Recurso;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IRecursoService
    {
        Task<Response<PaginatedList<RecursoPaginatedDto>>> GetPaginatedAsync(RecursoPaginatedRequest request, CancellationToken cancellationToken);
        Task<Response<int>> CreateAsync(RecursoCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(RecursoUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<RecursoByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<List<SelectItemDto>>> GetSelectByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken);
        Task<Response<List<RecursoAccionTreeNodeByAplicacionReponseDto>>> GetAccionesTreeNodeByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken);
        Task<Response<List<RecursoTreeNodeByAplicacionReponseDto>>> GetTreeNodeByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken);
        
        
        
        
        
        
        
        Task<Response<List<SelectItemDto>>> GetSelectAsync(CancellationToken cancellationToken);
        
    }
}
