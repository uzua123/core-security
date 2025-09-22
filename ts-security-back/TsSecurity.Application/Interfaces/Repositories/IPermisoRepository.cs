using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Permiso;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IPermisoRepository
    {
        Task<List<PermisoAccionByRolDto>> GetAccionesByRol(int idRol, CancellationToken cancellationToken);

        Task<List<ExportarExcelPermisoMatrizDto>> GetPermisoMatriz(int empresaId, CancellationToken cancellationToken);



    }
}
