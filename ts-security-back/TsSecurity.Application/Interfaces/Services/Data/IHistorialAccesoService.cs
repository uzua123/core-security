using TsSecurity.Application.DTOs.HistorialAcceso;
using TsSecurity.Application.DTOs;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IHistorialAccesoService
    {
        Task<Response<int>> CreateAsync(HistorialAccesoCreateRequest request, CancellationToken cancellationToken);
    }
}
