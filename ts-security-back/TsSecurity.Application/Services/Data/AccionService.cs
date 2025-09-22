using Mapster;
using MediatR;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Accion;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class AccionService : IAccionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccionRepository _accionRepository;
        private readonly IUsuarioContextService _usuarioContextService;

        public AccionService(
            IUnitOfWork unitOfWork,
            IAccionRepository accionRepository,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _accionRepository = accionRepository;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(AccionCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            var recurso = await _unitOfWork.Repository<Recurso>().FindByIdAsync(request.RecursoId, cancellationToken);
            if (recurso is null)
            {
                return Response<int>.Failure(MessageRecurso.NOT_EXISTS);
            }

            bool existAccion = await _unitOfWork.Repository<Accion>().ExistAsync(x => x.Nombre.Trim() == request.Nombre.Trim() && x.RecursoId == request.RecursoId, cancellationToken);
            if (existAccion)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            var accion = request.Adapt<Accion>();
            accion.Codigo = await _accionRepository.GenerarNuevoCodigoAsync(recurso.AplicacionId, cancellationToken);
            accion.Orden = await _accionRepository.GenerarNuevoOrdenByRecursoAsync(request.RecursoId, cancellationToken);
            accion.Estado = 1;
            accion.UsuarioCreacion = usuarioCreacion;
            accion.FechaCreacion = DateTime.Now;

            var result = await _unitOfWork.Repository<Accion>().AddAsync(accion);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(accion.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }

        public async Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var usuarioModificacion = _usuarioContextService.NombreCompleto;
            if (usuarioModificacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            if (id <= 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var accion = await _unitOfWork.Repository<Accion>().FindByIdAsync(id, cancellationToken);
            if (accion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existAccionAsignada = await _unitOfWork.Repository<Permiso>().ExistAsync(e => e.AccionId == accion.Id, cancellationToken);
            if (!existAccionAsignada)
            {
                int result = await _unitOfWork.Repository<Accion>().DeleteAsync(accion, cancellationToken);
                if (result == 0)
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
                }
                return Response<int>.Success(accion.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
            }

            accion.EsEliminado = true;
            accion.FechaModificacion = DateTime.Now;
            accion.UsuarioModificacion = usuarioModificacion;
            await _unitOfWork.Repository<Accion>().UpdatePartialAsync(accion, e => e.EsEliminado, e => e.FechaModificacion, e => e.UsuarioModificacion);

            return Response<int>.Success(accion.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<AccionByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<AccionByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var accion = await _unitOfWork.Repository<Accion>().FindByIdAsync(id, cancellationToken);
            if (accion is null)
            {
                return Response<AccionByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = accion.Adapt<AccionByIdDto>();

            return Response<AccionByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<AccionPaginatedDto>>> GetPaginatedAsync(AccionPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _accionRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<AccionPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(AccionUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioModificacion = _usuarioContextService.NombreCompleto;
            if (usuarioModificacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            if (request.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var accion = await _unitOfWork.Repository<Accion>().FindByIdAsync(request.Id, cancellationToken);
            if (accion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existAccion = await _unitOfWork.Repository<Accion>().ExistAsync(e => e.Nombre.Trim() == request.Nombre.Trim() && e.RecursoId == request.RecursoId && e.Id != request.Id, cancellationToken);
            if (existAccion)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }


            request.Adapt(accion);
            //accion.Estado = (byte)(request.Estado ? 1 : 0);
            accion.FechaModificacion = DateTime.Now;
            accion.UsuarioModificacion = usuarioModificacion;
            var result = await _unitOfWork.Repository<Accion>().UpdateAsync(accion);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }









    }
}
