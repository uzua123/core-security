using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Acceso;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IAccesoService
    {
        Task<Response<List<AccesoPermisosResponse>>> PermisosAsync(AccesoPermisoRequest request, int RolId, CancellationToken cancellationToken);
    }
}
