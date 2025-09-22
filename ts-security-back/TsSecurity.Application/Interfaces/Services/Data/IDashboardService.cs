using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Dashboard;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IDashboardService
    {
        Task<Response<DashboardResumenDto>> GetResumenAsync(CancellationToken cancellationToken);
        Task<Response<List<PorcentajeUsoAplicacionDto>>> GetPorcentajeUsoAplicacionAsync(CancellationToken cancellationToken);
        Task<Response<UsuariosActivosAnualDto>> GetUsuariosActivosAnualAsync(CancellationToken cancellationToken);
    }
}
