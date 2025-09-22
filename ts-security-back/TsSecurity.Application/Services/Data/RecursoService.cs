using Mapster;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class RecursoService : IRecursoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRecursoRepository _recursoRepository;
        private readonly IUsuarioContextService _usuarioContextService;

        public RecursoService(
            IUnitOfWork unitOfWork,
            IRecursoRepository recursoRepository,
            IUsuarioContextService usuarioContextService)
        {
            _unitOfWork = unitOfWork;
            _recursoRepository = recursoRepository;
            _usuarioContextService = usuarioContextService;
        }

        public async Task<Response<int>> CreateAsync(RecursoCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            bool existAplicacion = await _unitOfWork.Repository<Recurso>().ExistAsync(u => u.AplicacionId == request.AplicacionId && u.Nombre.Trim() == request.Nombre.Trim());
            if (existAplicacion)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }
            var fechaActual = DateTime.Now;

            var recurso = request.Adapt<Recurso>();
            recurso.Codigo = await _recursoRepository.GenerarNuevoCodigoPorAplicacionAsync(request.AplicacionId, cancellationToken);
            recurso.Orden = await _recursoRepository.GenerarNuevoOrdenByPadreYAplicacionAsync(request.RecursoPadreId, request.AplicacionId, cancellationToken);
            recurso.Estado = (byte)(request.Estado ? 1 : 0);
            recurso.UsuarioCreacion = usuarioCreacion;
            recurso.FechaCreacion = fechaActual;

            var result = await _unitOfWork.Repository<Recurso>().AddAsync(recurso);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }
            return Response<int>.Success(recurso.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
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
                return Response<int>.Failure(MessageRecurso.NOT_EXISTS);
            }

            var recurso = await _unitOfWork.Repository<Recurso>().FindByIdAsync(id, cancellationToken);
            if (recurso is null)
            {
                return Response<int>.Failure(MessageRecurso.NOT_EXISTS);
            }

            var tieneSubrecursos = await _unitOfWork.Repository<Recurso>().ExistAsync(x => x.RecursoPadreId == id, cancellationToken);
            if (tieneSubrecursos)
            {
                return Response<int>.Failure(MessageRecurso.HAS_CHILDREN);
            }

            bool tieneDependencias = await _unitOfWork.Repository<Accion>().ExistAsync(e => e.RecursoId == recurso.Id, cancellationToken);
            if (tieneDependencias)
            {
                return Response<int>.Failure(MessageRecurso.HAS_DEPENDENCIES);
            }

            int result = await _unitOfWork.Repository<Recurso>().DeleteAsync(recurso, cancellationToken);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_DELETE_ERROR);
            }
            return Response<int>.Success(recurso.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(RecursoUpdateRequestDto request, CancellationToken cancellationToken)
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
            request.RecursoPadreId = request.RecursoPadreId == 0 ? null : request.RecursoPadreId;

            var recurso = await _unitOfWork.Repository<Recurso>().FindByIdAsync(request.Id, cancellationToken);
            if (recurso is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existRecurso = await _unitOfWork.Repository<Recurso>().ExistAsync(m => m.AplicacionId == request.AplicacionId && m.Nombre.Trim() == request.Nombre.Trim() && m.Id != request.Id, cancellationToken);
            if (existRecurso)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_NAME);
            }

            var fechaActual = DateTime.Now;

            // Verifica si cambió el recurso padre
            if (recurso.RecursoPadreId != request.RecursoPadreId)
            {
                int nuevoOrden = 1;

                if (request.RecursoPadreId == null)
                {
                    var hermanos = await _unitOfWork.Repository<Recurso>()
                        .GetAllAsync(r => r.RecursoPadreId == null && r.AplicacionId == request.AplicacionId && r.Id != request.Id, cancellationToken);

                    nuevoOrden = hermanos.Any() ? hermanos.Max(r => r.Orden) + 1 : 1;
                }
                else
                {
                    var hermanos = await _unitOfWork.Repository<Recurso>()
                        .GetAllAsync(r => r.RecursoPadreId == request.RecursoPadreId && r.AplicacionId == request.AplicacionId && r.Id != request.Id, cancellationToken);

                    nuevoOrden = hermanos.Any() ? hermanos.Max(r => r.Orden) + 1 : 1;
                }

                recurso.Orden = nuevoOrden;
            }

            request.Adapt(recurso);
            recurso.Estado = (byte)(request.Estado ? 1 : 0);
            recurso.FechaModificacion = fechaActual;
            recurso.UsuarioModificacion = usuarioModificacion;

            var result = await _unitOfWork.Repository<Recurso>().UpdateAsync(recurso);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }

        

        public async Task<Response<List<RecursoAccionTreeNodeByAplicacionReponseDto>>> GetAccionesTreeNodeByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken)
        {
            if (aplicacionId <= 0)
            {
                return Response<List<RecursoAccionTreeNodeByAplicacionReponseDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(aplicacionId, cancellationToken);
            if (aplicacion is null)
            {
                return Response<List<RecursoAccionTreeNodeByAplicacionReponseDto>>.Failure(MessageAplicacion.NOT_EXISTS);
            }

            var listRecurso = await _recursoRepository.GetRecursoAccionesByAplicacion2(aplicacionId, cancellationToken);

            var acciones = MapTreeAcciones(listRecurso, null, "");

            var result = new List<RecursoAccionTreeNodeByAplicacionReponseDto>
            {
                new RecursoAccionTreeNodeByAplicacionReponseDto
                {
                    Key = "root",
                    Label = aplicacion.Nombre,
                    Data = new RecursoAccionTreeNodeResponseDto
                    {
                        AccionId = 0,
                        RecursoId = 0
                    },
                    Icon = "pi pi-sitemap",
                    Children = acciones
                }
            };

            return Response<List<RecursoAccionTreeNodeByAplicacionReponseDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<RecursoByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<RecursoByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var result = await _recursoRepository.GetById(id, cancellationToken);


            return Response<RecursoByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<RecursoPaginatedDto>>> GetPaginatedAsync(RecursoPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _recursoRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<RecursoPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }
        public async Task<Response<List<SelectItemDto>>> GetSelectByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken)
        {
            if (aplicacionId <= 0)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var result = await _recursoRepository.GetSelectByAplicacion(aplicacionId, cancellationToken);

            return Response<List<SelectItemDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetSelectAsync(CancellationToken cancellationToken)
        {
            var recursos = await _unitOfWork.Repository<Recurso>().GetAllAsync(e => !e.EsEliminado && e.Estado > 0, cancellationToken);
            if (recursos is null)
            {
                return Response<List<SelectItemDto>>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var list = recursos.Adapt<List<SelectItemDto>>();

            return Response<List<SelectItemDto>>.Success(list, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<RecursoTreeNodeByAplicacionReponseDto>>> GetTreeNodeByAplicacionAsync(int aplicacionId, CancellationToken cancellationToken)
        {
            if (aplicacionId <= 0)
            {
                return Response<List<RecursoTreeNodeByAplicacionReponseDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(aplicacionId, cancellationToken);
            if (aplicacion is null)
            {
                return Response<List<RecursoTreeNodeByAplicacionReponseDto>>.Failure(MessageAplicacion.NOT_EXISTS);
            }


            var listRecurso = await _recursoRepository.GetRecursoTreeNodeByAplicacion(aplicacionId, cancellationToken);

            var treeNodes = MapTreeRecurso(listRecurso, null, "");
           
            var result = new RecursoTreeNodeByAplicacionReponseDto
            {
                Key = "root",
                Label = aplicacion.Nombre,
                Data = new RecursoTreeNodeByAplicacionDataDto
                {
                    RecursoId = 0,
                    RecursoPadreId = 0
                },
                Icon = "pi pi-sitemap",
                Children = treeNodes
            };

            return Response<List<RecursoTreeNodeByAplicacionReponseDto>>.Success(new List<RecursoTreeNodeByAplicacionReponseDto> { result }, MessageConstant.MESSAGE_QUERY_SUCCESS);

        }

        public async Task<Response<List<RecursoTreeNodeByAplicacionReponseDto>>> GetTreeNodeByIdAsync(int idAplicacion, CancellationToken cancellationToken)
        {
            if (idAplicacion <= 0)
            {
                return Response<List<RecursoTreeNodeByAplicacionReponseDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }
            var listMenu = await _recursoRepository.GetRecursoByAplicacion(idAplicacion, cancellationToken);

            return Response<List<RecursoTreeNodeByAplicacionReponseDto>>.Success(null, MessageConstant.MESSAGE_QUERY_SUCCESS);

        }

        // Metodos privados
        private List<RecursoTreeNodeByAplicacionReponseDto> MapTreeRecurso(List<RecursoTreeNodeByAplicacionDto> listRecurso, int? parentId, string parentKey)
        {
            var children = listRecurso
                .Where(x => x.RecursoPadreId == parentId)
                .OrderBy(x => x.Orden)
                .ToList();

            var result = new List<RecursoTreeNodeByAplicacionReponseDto>();

            foreach (var menu in children)
            {
                string currentKey = string.IsNullOrEmpty(parentKey) ? menu.Id.ToString() : $"{parentKey}-{menu.Id}";

                // Crear los hijos normales (menús descendientes)
                var subNodes = MapTreeRecurso(listRecurso, menu.Id, currentKey);

                // Crear el nodo principal del menú
                var node = new RecursoTreeNodeByAplicacionReponseDto
                {
                    Key = currentKey,
                    Label = menu.Nombre,
                    Data = new RecursoTreeNodeByAplicacionDataDto
                    {
                        RecursoId = menu.Id,
                        RecursoPadreId = menu.RecursoPadreId ?? 0
                    },
                    Icon = menu.Icono,
                    Children = subNodes
                };

                result.Add(node);
            }

            return result;
        }

        private List<RecursoAccionTreeNodeByAplicacionReponseDto> MapTreeAcciones(List<RecursoAccionesTreeNodeByAplicacionDto> listRecurso, int? parentId, string parentKey)
        {
            var children = listRecurso
                .Where(x => x.RecursoPadreId == parentId)
                .OrderBy(x => x.Orden)
                .ToList();

            var result = new List<RecursoAccionTreeNodeByAplicacionReponseDto>();

            foreach (var menu in children)
            {
                string currentKey = string.IsNullOrEmpty(parentKey) ? menu.Id.ToString() : $"{parentKey}-{menu.Id}";

                // Crear los hijos normales (menús descendientes)
                var subNodes = MapTreeAcciones(listRecurso, menu.Id, currentKey);

                // Crear nodo para acciones si existen
                if (menu.Acciones != null && menu.Acciones.Any())
                {
                    var accionNodes = menu.Acciones.Select(a => new RecursoAccionTreeNodeByAplicacionReponseDto
                    {
                        Key = $"{currentKey}-accion-{a.Id}",
                        Label = a.Nombre,
                        Data = new RecursoAccionTreeNodeResponseDto
                        {
                            AccionId = a.Id,
                            RecursoId = menu.Id
                        },
                        Icon = "pi pi-bolt"
                    });

                    // Añadir el nodo de acciones como hijo adicional
                    if (subNodes == null) subNodes = new List<RecursoAccionTreeNodeByAplicacionReponseDto>();
                    //subNodes.Add(accionesNode);
                    subNodes.AddRange(accionNodes);
                }

                // Crear el nodo principal del menú
                var node = new RecursoAccionTreeNodeByAplicacionReponseDto
                {
                    Key = currentKey,
                    Label = menu.Nombre,
                    Data = new RecursoAccionTreeNodeResponseDto
                    {
                        AccionId = 0,
                        RecursoId = menu.Id
                    },
                    Icon = menu.Icono,
                    Children = subNodes
                };

                result.Add(node);
            }

            return result;
        }

       
    }
}
