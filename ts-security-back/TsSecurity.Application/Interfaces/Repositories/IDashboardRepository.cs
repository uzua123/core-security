using TsSecurity.Application.DTOs.Dashboard;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardResumenDto> GetResumen(CancellationToken cancellationToken);
        Task<UsuariosActivosAnualDto> GetUsuariosActivosAnualesAsync(CancellationToken cancellationToken);
        Task<List<PorcentajeUsoAplicacionDto>> GetPorcentajeUsoAplicacion(CancellationToken cancellationToken);
    }
}
