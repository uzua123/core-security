using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Security;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface ISecurityRepository
    {
        Task<LoginDto?> GetLogin(int usuarioId, CancellationToken cancellationToken); 
        Task<List<string>> GetAccionesByRecurso(string codigoRecurso);
        Task<bool> TienePermiso(int usuarioId, string accion, string recurso);
    }
}
