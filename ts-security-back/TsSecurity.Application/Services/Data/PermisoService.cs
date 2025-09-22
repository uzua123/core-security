using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Permiso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class PermisoService : IPermisoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioContextService _usuarioContextService;

        public PermisoService(
            IUnitOfWork unitOfWork,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(PermisoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            var repoPermiso = _unitOfWork.Repository<Permiso>();

            var permisosExistentes = await repoPermiso.GetAllAsync(p => p.AccionId == request.AccionId);

            if (!request.Roles.Any() && !permisosExistentes.Any())
            {
                return Response<int>.Failure(MessagePermiso.ROLE_REQUIRED_FOR_PERMISSION);
            }

            var rolesExistentesBD = permisosExistentes.Select(p => p.RolId).ToHashSet();
            var rolesRequest = request.Roles.ToHashSet();

            // Permisos a eliminar (existen en BD pero NO en request)
            var permisosAEliminar = permisosExistentes
                                    .Where(p => !rolesRequest.Contains(p.RolId))
                                    .ToList();

            // Permisos a agregar (existen en request pero NO en BD)
            var nuevosPermisos = rolesRequest
                                .Where(rolId => !rolesExistentesBD.Contains(rolId))
                                .Select(rolId => new Permiso
                                {
                                    AccionId = request.AccionId,
                                    RolId = rolId,
                                    UsuarioCreacion = usuarioCreacion,
                                    FechaCreacion = DateTime.Now
                                }).ToList();

            // Aplicar cambios
            if (permisosAEliminar.Any())
            {
                await repoPermiso.DeleteRangeAsync(permisosAEliminar);
            }

            if (nuevosPermisos.Any())
            {
                await repoPermiso.AddRangeAsync(nuevosPermisos);
            }

            if (!permisosAEliminar.Any() && !nuevosPermisos.Any())
            {
                return Response<int>.Success(0, MessagePermiso.NO_CHANGES);
            }

            return Response<int>.Success(1, MessagePermiso.CONFIGURED_SUCCESS);
        }

        public async Task<Response<List<int>>> GetByAccionIdAsync(int accionId, CancellationToken cancellationToken)
        {
            var permisos = await _unitOfWork.Repository<Permiso>()
                            .GetAllAsync(p => p.AccionId == accionId, cancellationToken);

            var list = permisos.Select(p => p.RolId).ToList();

            return Response<List<int>>.Success(list, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }
    }
}
