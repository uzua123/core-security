using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Permiso;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IPermisoService
    {
        Task<Response<int>> CreateAsync(PermisoCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<List<int>>> GetByAccionIdAsync(int accionId, CancellationToken cancellationToken);
    }
}
