using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Application.Services.Data
{
    public class ExportacionService : IExportacionService
    {
        private readonly IRecursoRepository _recursoRepository;
        private readonly IParametroRepository _parametroRepository;
        private readonly IAccionRepository _accionRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly IPermisoRepository _permisoRepository;
        private readonly IAplicacionRepository _aplicacionRepository;
        private readonly IUsuarioContextService _usuarioContextService;
        private readonly IExcelService _excelService;

        public ExportacionService(
            IRecursoRepository recursoRepository,
            IParametroRepository parametroRepository,
            IAccionRepository accionRepository,
            IUsuarioRepository usuarioRepository,
            IRolRepository rolRepository,
            IPermisoRepository permisoRepository,
            IAplicacionRepository aplicacionRepository,
            IUsuarioContextService usuarioContextService,
            IExcelService excelService)
        {
            _recursoRepository = recursoRepository;
            _parametroRepository = parametroRepository;
            _accionRepository = accionRepository;
            _usuarioRepository = usuarioRepository;
            _rolRepository = rolRepository;
            _permisoRepository = permisoRepository;
            _aplicacionRepository = aplicacionRepository;
            _usuarioContextService = usuarioContextService;
            _excelService = excelService;
        }

        public async Task<Response<ExportarExcelDto>> ExportarAsync(ExportarExcelRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<ExportarExcelDto>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }
            if (request.EmpresaId == 0 || request.AplicacionId == 0)
            {
                return Response<ExportarExcelDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var response = new ExportarExcelDto
            {
                NombreArchivo = string.Empty,
                Base64 = string.Empty
            };

            // Buscar aplicacion - empresa
            var datoGeneral = await _aplicacionRepository.GetDatosParaExcelAsync(request.EmpresaId, request.AplicacionId, cancellationToken);

            if (datoGeneral is null)
            {
                return Response<ExportarExcelDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            response.NombreArchivo = $"TsSecurity_{datoGeneral.Aplicacion}_{datoGeneral.Version}";

            // Consulta a parametros
            var tipoRecursos = await _parametroRepository.GetSelectByCodigoPadre("TIPO_RECURSO", cancellationToken);
            if (tipoRecursos is null)
            {
                return Response<ExportarExcelDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var tipoAcciones = await _parametroRepository.GetSelectByCodigoPadre("TIPO_ACCION", cancellationToken);
            if (tipoAcciones is null)
            {
                return Response<ExportarExcelDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            // ===================== Recurso =====================
            var listTipoRecurso = tipoRecursos
                                .Select(item => new ExportarExcelTipoRecursoDto
                                {
                                    Nombre = $"{item.Codigo} - {item.Nombre}"
                                })
                                .ToList();

            var listRecurso = await _recursoRepository.GetRecursosExportExcel(request.AplicacionId, cancellationToken);
            string hojaExcelRecurso = "Recurso";
            string[] columnasEsperadasRecurso = {
                "Codigo", "Tipo", "Nombre", "Descripcion", "Pertenece A", "Orden", "Eliminar", "Resultado", "Mensaje"
            };

            // ===================== Accion =====================
            var listTipoAccion = tipoAcciones
                                 .Select(item => new ExportarExcelTipoAccionDto
                                 {
                                     Nombre = $"{item.Codigo} - {item.Nombre}"
                                 })
                                 .ToList();

            var listAccion = await _accionRepository.GetAccionesExportExcel(request.AplicacionId, cancellationToken);
            string hojaExcelAccion = "Accion";
            string[] columnasEsperadasAccion = {
                "Recurso", "Codigo", "Nombre", "Orden", "Eliminar", "Resultado", "Mensaje", "Tipo Acción"
            };

            // ===================== Permiso =====================
            var listRol = await _rolRepository.GetRolesExportExcel(request.EmpresaId, cancellationToken);


            var listPermiso = await _permisoRepository.GetPermisoMatriz(request.EmpresaId, cancellationToken);
            string[] listRolPermiso = [];
            if (listPermiso.Any())
            {
                listRolPermiso = listPermiso[0].Roles.Select(r => r.RolNombre).ToArray();
            }

            var columnasEsperadasPermiso = new string[] { "Recurso - Acción" }
                                            .Concat(listRolPermiso)
                                            .ToArray();
            //columnasEsperadasPermiso = columnasEsperadasPermiso.Concat(new string[] { "Resultado", "Mensaje" }).ToArray();

            // ===================== Usuario =====================
            string hojaExcelUsuario = "Usuario";
            string[] columnasEsperadasUsuario = {
                "Login", "Apellido Paterno", "Apellido Materno", "Nombres", "Mail", "Rol", "Bloqueado", "Resultado", "Mensaje"
            };
            var listUsuario = await _usuarioRepository.GetUsuariosExportExcel(request.EmpresaId, cancellationToken);


            // ================== Genera Excel ====================
            var xlsGenerado = _excelService.generarExcelSistema(
                           datoGeneral.Empresa,
                           datoGeneral.Aplicacion,
                            listRecurso, columnasEsperadasRecurso, listTipoRecurso,
                            listAccion,
                            columnasEsperadasAccion,
                            listTipoAccion,

                            listUsuario,
                            columnasEsperadasUsuario,
                            listRol,

                            listPermiso,
                            columnasEsperadasPermiso

                            );

            response.Base64 = xlsGenerado;

            return Response<ExportarExcelDto>.Success(response, MessageConstant.MESSAGE_EXPORT_SUCCESS);
        }



    }
}
