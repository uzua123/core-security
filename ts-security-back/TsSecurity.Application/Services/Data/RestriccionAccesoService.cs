using Mapster;
using MediatR;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.RestriccionAcceso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class RestriccionAccesoService : IRestriccionAccesoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRestriccionAccesoRepository _restriccionAccesoRepository;
        private readonly IUsuarioContextService _usuarioContextService;

        public RestriccionAccesoService(
            IUnitOfWork unitOfWork,
            IRestriccionAccesoRepository restriccionAccesoRepository,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _restriccionAccesoRepository = restriccionAccesoRepository;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(RestriccionAccesoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool existUsuario = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.Id == request.UsuarioId, cancellationToken);
            if (!existUsuario)
            {
                return Response<int>.Failure(MessageUsuario.NOT_EXISTS);
            }

            bool existTipoMotivo = await _unitOfWork.Repository<Parametro>().ExistAsync(p => p.ValorEnteroParametro == request.TipoMotivoId && p.CodigoPadreParametro == ParametroConstant.MOTIVO_RESTRICCION, cancellationToken);
            if (!existTipoMotivo)
            {
                return Response<int>.Failure(MessageTipoMotivo.NOT_EXISTS);
            }

            var usuarioRestriccionAcceso = request.Adapt<RestriccionAcceso>();
            //usuarioRestriccionAcceso.Estado = (byte)(request.Estado ? 1 : 0);
            usuarioRestriccionAcceso.FechaCreacion = DateTime.Now;
            usuarioRestriccionAcceso.UsuarioCreacion = usuarioCreacion;

            var result = await _unitOfWork.Repository<RestriccionAcceso>().AddAsync(usuarioRestriccionAcceso, cancellationToken);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }

        public async Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var usuarioRestriccionAcceso = await _unitOfWork.Repository<RestriccionAcceso>().FindByIdAsync(id, cancellationToken);
            if (usuarioRestriccionAcceso is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            int result = await _unitOfWork.Repository<RestriccionAcceso>().DeleteAsync(usuarioRestriccionAcceso, cancellationToken);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(usuarioRestriccionAcceso.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<RestriccionAccesoByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<RestriccionAccesoByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var usuarioRestriccionAcceso = await _unitOfWork.Repository<RestriccionAcceso>().FindByIdAsync(id, cancellationToken);
            if (usuarioRestriccionAcceso is null)
            {
                return Response<RestriccionAccesoByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = usuarioRestriccionAcceso.Adapt<RestriccionAccesoByIdDto>();


            return Response<RestriccionAccesoByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<RestriccionAccesoByPaginated>>> GetPaginatedAsync(RestriccionAccesoPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _restriccionAccesoRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, request.UsuarioId, cancellationToken);

            return Response<PaginatedList<RestriccionAccesoByPaginated>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(RestriccionAccesoUpdateRequestDto request, CancellationToken cancellationToken)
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

            bool existUsuario = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.Id == request.UsuarioId, cancellationToken);
            if (!existUsuario)
            {
                return Response<int>.Failure(MessageUsuario.NOT_EXISTS);
            }

            bool existTipoMotivo = await _unitOfWork.Repository<Parametro>().ExistAsync(p => p.ValorEnteroParametro == request.TipoMotivoId && p.CodigoPadreParametro == ParametroConstant.MOTIVO_RESTRICCION, cancellationToken);
            if (!existTipoMotivo)
            {
                return Response<int>.Failure(MessageTipoMotivo.NOT_EXISTS);
            }

            var usuarioRestriccionAcceso = await _unitOfWork.Repository<RestriccionAcceso>().FindByIdAsync(request.Id, cancellationToken);
            if (usuarioRestriccionAcceso is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            request.Adapt(usuarioRestriccionAcceso);
            //usuarioRestriccionAcceso.Estado = (byte)(request.Estado ? 1 : 0);
            usuarioRestriccionAcceso.FechaModificacion = DateTime.Now;
            usuarioRestriccionAcceso.UsuarioModificacion = usuarioModificacion;

            var result = await _unitOfWork.Repository<RestriccionAcceso>().UpdateAsync(usuarioRestriccionAcceso, cancellationToken);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }
    }
}
