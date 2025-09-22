using Mapster;
using System;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.DTOs.Rol;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class RolService: IRolService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRolRepository _rolRepository;
        private readonly IUsuarioContextService _usuarioContextService;

        public RolService(
            IUnitOfWork unitOfWork,
            IRolRepository rolRepository,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _rolRepository = rolRepository;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(RolCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool existRol = await _unitOfWork.Repository<Rol>().ExistAsync(u => u.EmpresaId == request.EmpresaId && u.Nombre.Trim() == request.Nombre.Trim(), cancellationToken);
            if (existRol)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            var rol = request.Adapt<Rol>();
            rol.Codigo = await _rolRepository.GenerarNuevoCodigoAsync(request.EmpresaId, cancellationToken);
            rol.Estado = (byte)(request.Estado ? 1 : 0);
            rol.UsuarioCreacion = usuarioCreacion;
            rol.FechaCreacion = DateTime.Now;

            var result = await _unitOfWork.Repository<Rol>().AddAsync(rol, cancellationToken);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(rol.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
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

            var rol = await _unitOfWork.Repository<Rol>().FindByIdAsync(id, cancellationToken);
            if (rol is null)
            {
                return Response<int>.Failure(MessageRol.NOT_EXISTS);
            }

            bool existRolAsignado = await _unitOfWork.Repository<Permiso>().ExistAsync(e => e.RolId == id, cancellationToken);
            if (!existRolAsignado)
            {
                int result = await _unitOfWork.Repository<Rol>().DeleteAsync(rol, cancellationToken);
                if (result == 0)
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
                }
                return Response<int>.Success(rol.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
            }

            rol.EsEliminado = true;
            rol.FechaModificacion = DateTime.Now;
            rol.UsuarioModificacion = usuarioModificacion;
            await _unitOfWork.Repository<Rol>().UpdatePartialAsync(rol, e => e.EsEliminado, e => e.FechaModificacion, e => e.UsuarioModificacion);

            return Response<int>.Success(rol.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetAplicacionesAsignadasByRolAsync(int rolId, CancellationToken cancellationToken)
        {
            if (rolId <= 0)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var result = await _rolRepository.GetAplicacionAsignadasById(rolId, cancellationToken);
            if (result is null)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_FAILED);
            }


            return Response<List<SelectItemDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<RolByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<RolByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var rol = await _unitOfWork.Repository<Rol>().FindByIdAsync(id, cancellationToken);
            if (rol is null)
            {
                return Response<RolByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = rol.Adapt<RolByIdDto>();

            return Response<RolByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<RolPaginatedDto>>> GetPaginatedAsync(RolPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _rolRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<RolPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken)
        {
            var roles = await _unitOfWork.Repository<Rol>().GetAllAsync(r => !r.EsEliminado && r.Estado > 0 && r.EmpresaId == empresaId, cancellationToken);
            if (roles is null)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var list = roles.Adapt<List<SelectItemDto>>();

            return Response<List<SelectItemDto>>.Success(list, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(RolUpdateRequestDto request, CancellationToken cancellationToken)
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

            var rol = await _unitOfWork.Repository<Rol>().FindByIdAsync(request.Id, cancellationToken);
            if (rol is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existRol = await _unitOfWork.Repository<Rol>().ExistAsync(m => m.EmpresaId == request.EmpresaId && m.Nombre.Trim() == request.Nombre.Trim() && m.Id != request.Id);
            if (existRol)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            request.Adapt(rol);
            rol.Estado = (byte)(request.Estado ? 1 : 0);
            rol.FechaModificacion = DateTime.Now;
            rol.UsuarioModificacion = usuarioModificacion;
            var result = await _unitOfWork.Repository<Rol>().UpdateAsync(rol);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }


        public async Task<Response<List<RolTreeNodeResponseDto>>> GetTreeNodeByEmpresaAsync(int empresaId, CancellationToken cancellationToken)
        {
            if (empresaId <= 0)
            {
                return Response<List<RolTreeNodeResponseDto>>.Failure(MessageConstant.MESSAGE_QUERY_EMPTY);
            }

            var empresa = await _unitOfWork.Repository<Empresa>().FindByIdAsync(empresaId, cancellationToken);
            if (empresa is null)
            {
                return Response<List<RolTreeNodeResponseDto>>.Failure(MessageEmpresa.NOT_EXISTS);
            }

            var listRol = await _rolRepository.GetTreeNodeByEmpresa(empresaId, cancellationToken);
            if (listRol is null)
            {
                return Response<List<RolTreeNodeResponseDto>>.Success(new(), MessageConstant.MESSAGE_QUERY_EMPTY);
            }

            var roles = MapTreeNodeRoles(listRol);

            var result = new List<RolTreeNodeResponseDto>(){ 
                new RolTreeNodeResponseDto
                {
                    Key = "root",
                    Label = empresa.RazonSocial,
                    Data = "0",
                    Icon = "pi pi-sitemap",
                    Children = roles
                } 
            };

            return Response<List<RolTreeNodeResponseDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }


        // Metodos privados
        private List<RolTreeNodeResponseDto> MapTreeNodeRoles(List<RolTreeNodeByEmpresaDto> listRecurso)
        {
            var result = new List<RolTreeNodeResponseDto>();

            foreach (var menu in listRecurso)
            {
                var node = new RolTreeNodeResponseDto
                {
                    Key = menu.Id.ToString(),
                    Label = menu.Nombre,
                    Data = menu.Id.ToString(),
                    Icon = "pi pi-users"
                };

                result.Add(node);
            }

            return result;
        }


    }
}
