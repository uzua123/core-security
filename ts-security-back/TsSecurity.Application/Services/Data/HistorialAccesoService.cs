using Mapster;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.HistorialAcceso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class HistorialAccesoService: IHistorialAccesoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioContextService _usuarioContextService;

        public HistorialAccesoService(IUnitOfWork unitOfWork, IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(HistorialAccesoCreateRequest request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            var historial = request.Adapt<HistorialAcceso>();
            historial.FechaAcceso = DateTime.Now;

            var result = await _unitOfWork.Repository<HistorialAcceso>().AddAsync(historial);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(historial.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }




    }
}
