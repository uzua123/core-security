using Mapster;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Empresa;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class EmpresaService: IEmpresaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioContextService _usuarioContextService;
        private readonly IEmpresaRepository _empresaRepository;

        public EmpresaService(
        IUnitOfWork unitOfWork,
            IUsuarioContextService usuarioContextService,
            IEmpresaRepository empresaRepository
            )
        {
            _unitOfWork = unitOfWork;
            _usuarioContextService = usuarioContextService;
            _empresaRepository = empresaRepository;
        }

        public async Task<Response<int>> CreateAsync(EmpresaCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool existEmpresa = await _unitOfWork.Repository<Empresa>().ExistAsync(u => u.RazonSocial.Trim() == request.RazonSocial.Trim(), cancellationToken);
            if (existEmpresa)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            var empresa = request.Adapt<Empresa>();
            empresa.Codigo = await _empresaRepository.GenerarNuevoCodigoAsync(cancellationToken);
            empresa.Estado = (byte)(request.Estado ? 1 : 0);
            empresa.UsuarioCreacion = usuarioCreacion;
            empresa.FechaCreacion = DateTime.Now;

            var result = await _unitOfWork.Repository<Empresa>().AddAsync(empresa);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(empresa.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(EmpresaUpdateRequestDto request, CancellationToken cancellationToken)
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

            var empresa = await _unitOfWork.Repository<Empresa>().FindByIdAsync(request.Id, cancellationToken);
            if (empresa is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existEmpresa = await _unitOfWork.Repository<Empresa>().ExistAsync(e => e.RazonSocial.Trim() == request.RazonSocial.Trim() && e.Id != request.Id, cancellationToken);
            if (existEmpresa)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            request.Adapt(empresa);
            empresa.Estado = (byte)(request.Estado ? 1 : 0);
            empresa.FechaModificacion = DateTime.Now;
            empresa.UsuarioModificacion = usuarioModificacion;
            var result = await _unitOfWork.Repository<Empresa>().UpdateAsync(empresa);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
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

            var empresa = await _unitOfWork.Repository<Empresa>().FindByIdAsync(id, cancellationToken);
            if (empresa is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existEmpresaAsignada = await _unitOfWork.Repository<Aplicacion>().ExistAsync(e => e.EmpresaId == empresa.Id, cancellationToken);
            if (!existEmpresaAsignada)
            {
                int result = await _unitOfWork.Repository<Empresa>().DeleteAsync(empresa, cancellationToken);
                if (result == 0)
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
                }
                return Response<int>.Success(empresa.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
            }

            empresa.EsEliminado = true;
            empresa.FechaModificacion = DateTime.Now;
            empresa.UsuarioModificacion = usuarioModificacion;
            await _unitOfWork.Repository<Empresa>().UpdatePartialAsync(empresa, e => e.EsEliminado, e => e.FechaModificacion, e => e.UsuarioModificacion);

            return Response<int>.Success(empresa.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<EmpresaByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<EmpresaByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var empresa = await _unitOfWork.Repository<Empresa>().FindByIdAsync(id, cancellationToken);
            if (empresa is null)
            {
                return Response<EmpresaByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = empresa.Adapt<EmpresaByIdDto>();

            return Response<EmpresaByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<EmpresaPaginatedDto>>> GetPaginatedAsync(EmpresaPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _empresaRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<EmpresaPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetSelectItemsAsync(CancellationToken cancellationToken)
        {
            var empresas = await _unitOfWork.Repository<Empresa>().GetAllAsync(e => !e.EsEliminado && e.Estado > 0, cancellationToken);
            if (empresas is null)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var list = empresas.Adapt<List<SelectItemDto>>();

            return Response<List<SelectItemDto>>.Success(list, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }
    }
}
