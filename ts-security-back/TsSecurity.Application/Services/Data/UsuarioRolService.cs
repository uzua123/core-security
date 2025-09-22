using Mapster;
using MediatR;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.UsuarioRol;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class UsuarioRolService : IUsuarioRolService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioRolRepository _usuarioRolRepository;
        private readonly IUsuarioContextService _usuarioContextService;

        public UsuarioRolService(
            IUnitOfWork unitOfWork,
            IUsuarioRolRepository usuarioRolRepository,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _usuarioRolRepository = usuarioRolRepository;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(UsuarioRolCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool existRol = await _unitOfWork.Repository<Rol>().ExistAsync(u => u.Id == request.RolId, cancellationToken);
            if (!existRol)
            {
                return Response<int>.Failure(MessageRol.NOT_EXISTS);
            }

            bool existUsuario = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.Id == request.UsuarioId, cancellationToken);
            if (!existUsuario)
            {
                return Response<int>.Failure(MessageUsuario.NOT_EXISTS);
            }

            bool existUsuarioRol = await _unitOfWork.Repository<UsuarioRol>().ExistAsync(u => u.UsuarioId == request.UsuarioId, cancellationToken);
            if (existUsuarioRol)
            {
                return Response<int>.Failure(MessageUsuarioRol.EXISTS_ASSIGNED);
            }


            var fechaActual = DateTime.Now;

            var usuarioRol = new UsuarioRol()
            {
                UsuarioId = request.UsuarioId,
                RolId = request.RolId,
                FechaAsignacion = fechaActual,
                FechaInicio = request.FechaInicio,
                FechaExpiracion = request.FechaExpiracion,
                FechaCreacion = fechaActual,
                UsuarioCreacion = usuarioCreacion
            };

            await _unitOfWork.Repository<UsuarioRol>().AddAsync(usuarioRol);

            return Response<int>.Success(1, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }

        public async Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<int>.Failure(MessageUsuarioRol.NOT_EXISTS);
            }

            var usuarioRol = await _unitOfWork.Repository<UsuarioRol>().GetAsync(u => u.Id == id, cancellationToken);
            if (usuarioRol is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_QUERY_EMPTY);
            }

            await _unitOfWork.Repository<UsuarioRol>().DeleteAsync(usuarioRol, cancellationToken);

            return Response<int>.Success(1, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<UsuarioRolByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<UsuarioRolByIdDto>.Failure(MessageUsuarioRol.NOT_EXISTS);
            }

            var result = await _usuarioRolRepository.GetById(id, cancellationToken);
            if (result is null)
            {
                return Response<UsuarioRolByIdDto>.Failure(MessageUsuarioRol.NOT_EXISTS);
            }

            return Response<UsuarioRolByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<UsuarioRolPaginatedDto>>> GetPaginatedAsync(UsuarioRolPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _usuarioRolRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<UsuarioRolPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(UsuarioRolUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioModificacion = _usuarioContextService.NombreCompleto;
            if (usuarioModificacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            if (request.Id == 0)
            {
                return Response<int>.Failure(MessageUsuarioRol.NOT_EXISTS);
            }

            bool existRol = await _unitOfWork.Repository<Rol>().ExistAsync(u => u.Id == request.RolId, cancellationToken);
            if (!existRol)
            {
                return Response<int>.Failure(MessageRol.NOT_EXISTS);
            }

            bool existUsuario = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.Id == request.UsuarioId, cancellationToken);
            if (!existUsuario)
            {
                return Response<int>.Failure(MessageUsuario.NOT_EXISTS);
            }

            bool existUsuarioRol = await _unitOfWork.Repository<UsuarioRol>().ExistAsync(u => u.UsuarioId == request.UsuarioId && u.Id != request.Id, cancellationToken);
            if (existUsuarioRol)
            {
                return Response<int>.Failure(MessageUsuarioRol.EXISTS_ASSIGNED);
            }

            var usuarioRol = await _unitOfWork.Repository<UsuarioRol>().FindByIdAsync(request.Id, cancellationToken);
            if (usuarioRol is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            request.Adapt(usuarioRol);
            usuarioRol.FechaModificacion = DateTime.Now;
            usuarioRol.UsuarioModificacion = usuarioModificacion;

            var result = await _unitOfWork.Repository<UsuarioRol>().UpdateAsync(usuarioRol);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(1, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }
    }
}
