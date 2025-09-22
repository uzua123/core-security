using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.DTOs.Common;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IAplicacionService
    {
        Task<Response<int>> CreateAsync(AplicacionCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(AplicacionUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<AplicacionByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<AplicacionPaginatedDto>>> GetPaginatedAsync(AplicacionPaginatedRequest request, CancellationToken cancellationToken);
        Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken);


    }
}
