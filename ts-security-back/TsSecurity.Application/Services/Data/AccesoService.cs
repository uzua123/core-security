using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Acceso;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.DTOs.Security;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class AccesoService : IAccesoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRecursoRepository _recursoRepository;
        private readonly IPermisoRepository _permisoRepository;

        public AccesoService(
            IUnitOfWork unitOfWork,
            IRecursoRepository recursoRepository,
            IPermisoRepository permisoRepository
        )
        {
            _unitOfWork = unitOfWork;
            _recursoRepository = recursoRepository;
            _permisoRepository = permisoRepository;
        }

        public async Task<Response<List<AccesoPermisosResponse>>> PermisosAsync(AccesoPermisoRequest request, int RolId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.CodigoEmpresa))
            {
                return Response<List<AccesoPermisosResponse>>.Failure(MessageEmpresa.NOT_EXISTS);
            }
            if (string.IsNullOrEmpty(request.CodigoAplicacion))
            {
                return Response<List<AccesoPermisosResponse>>.Failure(MessageAplicacion.NOT_EXISTS);
            }
            if (RolId <= 0)
            {
                return Response<List<AccesoPermisosResponse>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            // Consulta la aplicacion
            var aplicacion = await _unitOfWork.Repository<Aplicacion>().GetAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.Codigo == request.CodigoAplicacion && x.Empresa.Codigo == request.CodigoEmpresa
                                    , cancellationToken);
            if (aplicacion is null)
            {
                return Response<List<AccesoPermisosResponse>>.Failure(MessageAplicacion.NOT_EXISTS);
            }

            List<SecurityMenuItemDto> result = new List<SecurityMenuItemDto>();
            var recursos = await _recursoRepository.GetRecursosPermitidosPorRolAsync(aplicacion.Id,RolId, cancellationToken);
            if (recursos is null || !recursos.Any())
            {
                return Response<List<AccesoPermisosResponse>>.Success(new List<AccesoPermisosResponse>(), MessageConstant.MESSAGE_QUERY_SUCCESS);
            }

            // Obtiene los tipos de recurso
            var listTipoRecurso = await _unitOfWork.Repository<Parametro>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO
                                    , cancellationToken);

            // Obtiene los padres de los recursos
            var listRecursosConPadres = new List<RecursoByRolExternalDto>();
            foreach (var item in recursos)
            {
                listRecursosConPadres.Add(item);
                if (item.RecursoPadreId != null && item.RecursoPadreId >= 0)
                {
                    await AgregarPadresRecursivosAsync(listRecursosConPadres, item.RecursoPadreId, listTipoRecurso.ToList(), cancellationToken);
                }
                else
                {
                    item.RecursoPadreId = 0;
                }
                    
            }

            recursos = new List<RecursoByRolExternalDto>();
            recursos = listRecursosConPadres
                    .OrderBy(x => x.RecursoPadreId)
                    .ThenBy(x => x.Orden)
                    .ToList();

            var accionesRecurso = await _permisoRepository.GetAccionesByRol(RolId, cancellationToken);

            // Agrupar acciones por MenuId
            var accionesPorMenu = accionesRecurso
                .GroupBy(a => a.RecursoId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.CodigoAccion).ToList());

            // Crear un diccionario para mapear cada menú por su ID
            var menuMap = recursos.ToDictionary(m => m.RecursoId, m => m);
            // Identificar los menús raíz (sin padre)
            var rootRecursos = recursos.Where(m => m.RecursoPadreId == 0).ToList();

            // Construir el menú recursivamente
            var result1 = BuildRecursoTree(rootRecursos, menuMap, accionesPorMenu);


            return Response<List<AccesoPermisosResponse>>.Success(result1, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }


        // Metodos privados
        private List<AccesoPermisosResponse> BuildRecursoTree(List<RecursoByRolExternalDto> parentRecursos, Dictionary<int, RecursoByRolExternalDto> menuMap, Dictionary<int, List<string>> accionesPorMenu)
        {
            var menuItems = new List<AccesoPermisosResponse>();

            foreach (var parentMenu in parentRecursos)
            {
                // Validar que el menú padre exista en el mapa
                if (!menuMap.ContainsKey(parentMenu.RecursoId))
                {
                    continue;
                }

                // Obtener las acciones del menú actual si existen
                accionesPorMenu.TryGetValue(parentMenu.RecursoId, out var acciones);

                // Crear el nodo actual
                var menuItem = new AccesoPermisosResponse
                {
                    CodigoRecurso = parentMenu.Codigo,
                    NombreRecurso = parentMenu.Nombre,
                    DescripcionRecurso = parentMenu.Descripcion ?? string.Empty,
                    CodigoTipoRecurso = parentMenu.CodigoTipoRecurso,
                    NombreTipoRecurso = parentMenu.NombreTipoRecurso,
                    Acciones = acciones
                };

                // Buscar hijos del menú actual
                var childRecursos = menuMap.Values
                    .Where(child => child.RecursoPadreId == parentMenu.RecursoId)
                    .OrderBy(child => child.Orden)
                    .ToList();

                // Si hay hijos, construir recursivamente y asignar a Items
                if (childRecursos.Any())
                {
                    menuItem.Items = BuildRecursoTree(childRecursos, menuMap, accionesPorMenu);
                }

                // Agregar el nodo al resultado
                menuItems.Add(menuItem);
            }

            return menuItems;
        }

        private async Task AgregarPadresRecursivosAsync(List<RecursoByRolExternalDto> lista, int? recursoPadreId, List<Parametro> listaTipoRecurso, CancellationToken cancellationToken)
        {
            if (recursoPadreId is null || recursoPadreId < 0)
                return;

            var padre = await _unitOfWork.Repository<Recurso>().GetAsync(x => x.Id == recursoPadreId, cancellationToken);
            if (padre is null)
                return;


            // Buscar el tipo recurso
            var tipoRecurso = listaTipoRecurso.Where(x => x.ValorEnteroParametro == padre.TipoRecurso).FirstOrDefault();

            var dto = new RecursoByRolExternalDto
            {
                RecursoId = padre.Id,
                RecursoPadreId = padre.RecursoPadreId ?? 0,
                Codigo = padre.Codigo,
                Nombre = padre.Nombre,
                Descripcion = padre.Descripcion,
                EnlaceEnrutador = padre.EnlaceEnrutador,
                Orden = padre.Orden,
                CodigoTipoRecurso = tipoRecurso?.CodigoParametro ?? string.Empty,
                NombreTipoRecurso = tipoRecurso?.NombreParametro ?? string.Empty
            };

            // Evita duplicados
            if (!lista.Any(x => x.RecursoId == dto.RecursoId))
            {
                lista.Add(dto);
                await AgregarPadresRecursivosAsync(lista, dto.RecursoPadreId,listaTipoRecurso, cancellationToken);
            }
        }

    }
}