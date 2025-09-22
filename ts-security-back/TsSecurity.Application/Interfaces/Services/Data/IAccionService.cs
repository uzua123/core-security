using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Accion;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IAccionService
    {
        Task<Response<int>> CreateAsync(AccionCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(AccionUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<Response<AccionByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<AccionPaginatedDto>>> GetPaginatedAsync(AccionPaginatedRequest request, CancellationToken cancellationToken);


    }
}
