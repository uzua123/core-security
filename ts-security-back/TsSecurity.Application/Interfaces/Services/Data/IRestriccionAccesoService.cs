using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.RestriccionAcceso;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IRestriccionAccesoService
    {
        Task<Response<int>> CreateAsync(RestriccionAccesoCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(RestriccionAccesoUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<RestriccionAccesoByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<RestriccionAccesoByPaginated>>> GetPaginatedAsync(RestriccionAccesoPaginatedRequest request, CancellationToken cancellationToken);
    }
}
