using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Dashboard;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Application.Services.Data
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<Response<DashboardResumenDto>> GetResumenAsync(CancellationToken cancellationToken)
        {
            var result = await _dashboardRepository.GetResumen(cancellationToken);

            return Response<DashboardResumenDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<PorcentajeUsoAplicacionDto>>> GetPorcentajeUsoAplicacionAsync(CancellationToken cancellationToken)
        {
            var result = await _dashboardRepository.GetPorcentajeUsoAplicacion(cancellationToken);

            return Response<List<PorcentajeUsoAplicacionDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }


        public async Task<Response<UsuariosActivosAnualDto>> GetUsuariosActivosAnualAsync(CancellationToken cancellationToken)
        {
            var result = await _dashboardRepository.GetUsuariosActivosAnualesAsync(cancellationToken);

            return Response<UsuariosActivosAnualDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }
    }
}
