using Mapster;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class AplicacionService: IAplicacionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioContextService _usuarioContextService;
        private readonly IAplicacionRepository _aplicacionRepository;

        public AplicacionService(
            IUnitOfWork unitOfWork,
            IUsuarioContextService usuarioContextService,
             IAplicacionRepository aplicacionRepository)
        {
            _unitOfWork = unitOfWork;
            _usuarioContextService = usuarioContextService;
            _aplicacionRepository = aplicacionRepository;
        }

        public async Task<Response<int>> CreateAsync(AplicacionCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool ExistAplicacion = await _unitOfWork.Repository<Aplicacion>().ExistAsync(u => u.EmpresaId == request.EmpresaId && u.Nombre.Trim() == request.Nombre.Trim());
            if (ExistAplicacion)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            var aplicacion = request.Adapt<Aplicacion>();
            aplicacion.Codigo = await _aplicacionRepository.GenerarNuevoCodigoPorEmpresaAsync(request.EmpresaId, cancellationToken);
            aplicacion.Estado = (byte)(request.Estado ? 1 : 0);
            aplicacion.UsuarioCreacion = usuarioCreacion;
            aplicacion.FechaCreacion = DateTime.Now;

            var result = await _unitOfWork.Repository<Aplicacion>().AddAsync(aplicacion);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(aplicacion.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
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

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(id, cancellationToken);
            if (aplicacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existAplicacionAsignada = await _unitOfWork.Repository<Recurso>().ExistAsync(e => e.AplicacionId == aplicacion.Id, cancellationToken);
            if (!existAplicacionAsignada)
            {
                int result = await _unitOfWork.Repository<Aplicacion>().DeleteAsync(aplicacion, cancellationToken);
                if (result == 0)
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
                }
                return Response<int>.Success(aplicacion.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
            }

            aplicacion.EsEliminado = true;
            aplicacion.FechaModificacion = DateTime.Now;
            aplicacion.UsuarioModificacion = usuarioModificacion;
            await _unitOfWork.Repository<Aplicacion>().UpdatePartialAsync(aplicacion, e => e.EsEliminado, e => e.FechaModificacion, e => e.UsuarioModificacion);

            return Response<int>.Success(aplicacion.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<AplicacionByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<AplicacionByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(id, cancellationToken);
            if (aplicacion is null)
            {
                return Response<AplicacionByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = aplicacion.Adapt<AplicacionByIdDto>();

            return Response<AplicacionByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<AplicacionPaginatedDto>>> GetPaginatedAsync(AplicacionPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _aplicacionRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<AplicacionPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken)
        {
            var aplicaciones = await _unitOfWork.Repository<Aplicacion>().GetAllAsync(r => !r.EsEliminado && r.Estado > 0 && r.EmpresaId == empresaId, cancellationToken);
            if (aplicaciones is null)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var list = aplicaciones.Adapt<List<SelectItemDto>>();

            return Response<List<SelectItemDto>>.Success(list, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(AplicacionUpdateRequestDto request, CancellationToken cancellationToken)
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

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(request.Id, cancellationToken);
            if (aplicacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existAplicacion = await _unitOfWork.Repository<Aplicacion>().ExistAsync(x => x.EmpresaId == request.EmpresaId && x.Nombre.Trim() == request.Nombre.Trim() && x.Id != request.Id);
            if (existAplicacion)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            request.Adapt(aplicacion);
            aplicacion.Estado = (byte)(request.Estado ? 1 : 0);
            aplicacion.FechaModificacion = DateTime.Now;
            aplicacion.UsuarioModificacion = usuarioModificacion;
            var result = await _unitOfWork.Repository<Aplicacion>().UpdateAsync(aplicacion);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }
    
        
    
    
    
    }
}
