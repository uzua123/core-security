using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Importacion;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class ImportacionService : IImportacionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccionRepository _accionRepository;
        private readonly IUsuarioContextService _usuarioContextService;
        private readonly IExcelService _excelService;

        public ImportacionService(
            IUnitOfWork unitOfWork,
            IAccionRepository accionRepository,
            IUsuarioContextService usuarioContextService,
            IExcelService excelService)
        {
            _unitOfWork = unitOfWork;
            _accionRepository = accionRepository;
            _usuarioContextService = usuarioContextService;
            _excelService = excelService;
        }

        public async Task<Response<ImportacionExcelDto>> ImportarAsync(ImportarExcelRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<ImportacionExcelDto>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            var response = new ImportacionExcelDto
            {
                NombreArchivo = request.Archivo.FileName,
                Hojas = new List<ResumenImportacionExcelHoja>()
            };

            if (request.Archivo == null || request.Archivo.Length == 0)
                return Response<ImportacionExcelDto>.Failure("Archivo Excel no válido.");

            // Etapas de importacion:
            string EtapaValidacion = "Validación";
            string EtapaRegistro = "Registro";

            // ===================== Recurso =====================
            string hojaExcelRecurso = "Recurso";
            var filasRecurso = await _excelService.LeerHojaAsync(request.Archivo, hojaExcelRecurso);

            string[] columnasEsperadasRecurso = {
                "Codigo", "Tipo", "Nombre", "Descripcion", "Pertenece A", "Orden", "Eliminar", "Resultado", "Mensaje"
            };

            if (!ValidarColumnasEncabezado(columnasEsperadasRecurso, filasRecurso, out string mensajeError))
            {
                return Response<ImportacionExcelDto>.Failure(mensajeError);
            }

            var recursosDto = MapearRecursosExcel(filasRecurso);

            var recursosConErrores = recursosDto.Where(x => x.Resultado == "Incorrecto").ToList();
            if (recursosConErrores.Any())
            {
                var resumenRecursoError = ResumenImportacionRecurso(hojaExcelRecurso, columnasEsperadasRecurso, recursosConErrores, EtapaValidacion);

                response.Hojas.Add(resumenRecursoError);
            }
            else
            {
                var listRecursosProcesados = await ProcesarRecursos(recursosDto, request.AplicacionId, cancellationToken);

                var listRecursosConErrores = listRecursosProcesados.Where(x => x.Resultado == "Incorrecto").ToList();
                if (listRecursosConErrores.Any())
                {
                    var listRecursosReprocesados = await ProcesarRecursos(listRecursosConErrores, request.AplicacionId, cancellationToken);

                    var nuevosResultados = new List<RecursoExcelDto>();
                    foreach (var recurso in listRecursosProcesados)
                    {
                        if (recurso.Resultado == "Correcto")
                        {
                            nuevosResultados.Add(recurso);
                        }
                        else
                        {
                            var reprocesado = listRecursosReprocesados.FirstOrDefault(r => r.Codigo == recurso.Codigo);
                            nuevosResultados.Add(reprocesado ?? recurso);
                        }
                    }

                    listRecursosProcesados = nuevosResultados;
                }

                var resumenRecurso = ResumenImportacionRecurso(hojaExcelRecurso, columnasEsperadasRecurso, listRecursosProcesados, EtapaRegistro);
                response.Hojas.Add(resumenRecurso);
            }

            // ===================== Accion =====================
            string hojaExcelAccion = "Accion";
            var filasAccion = await _excelService.LeerHojaAsync(request.Archivo, hojaExcelAccion);

            string[] columnasEsperadasAccion = {
                "Recurso", "Codigo", "Nombre", "Orden", "Tipo Acción", "Eliminar", "Resultado", "Mensaje"
            };

            if (!ValidarColumnasEncabezado(columnasEsperadasAccion, filasAccion, out string mensajeErrorAccion))
            {
                return Response<ImportacionExcelDto>.Failure(mensajeErrorAccion);
            }

            var accionDto = MapearAccionesExcel(filasAccion);
            var listAccionesConErrores = accionDto.Where(x => x.Resultado == "Incorrecto").ToList();
            if (listAccionesConErrores.Any())
            {
                var resumenAccionConErrores = ResumenImportacionAccion(hojaExcelAccion, columnasEsperadasAccion, accionDto, EtapaValidacion);
                response.Hojas.Add(resumenAccionConErrores);
            }
            else
            {
                var listAccionesProcesados = await ProcesarAcciones(accionDto, request.AplicacionId, cancellationToken);
                var resumenImportacionAccion = ResumenImportacionAccion(hojaExcelAccion, columnasEsperadasAccion, listAccionesProcesados, EtapaRegistro);
                response.Hojas.Add(resumenImportacionAccion);
            }

            // ===================== Permiso =====================
            string hojaExcelPermiso = "Permiso";
            var filasPermiso = await _excelService.LeerHojaRolesAsync(request.Archivo, hojaExcelPermiso);

            string[] columnasEsperadasPermiso = {
                "Recurso - Acción", "Resultado", "Mensaje"
            };

            var listPermisosProcesados = await ProcesarPermisos(filasPermiso, request.EmpresaId, request.AplicacionId, cancellationToken);
            var resumenImportacionPermiso = ResumenImportacionPermiso(hojaExcelPermiso, columnasEsperadasPermiso, listPermisosProcesados, EtapaRegistro);
            response.Hojas.Add(resumenImportacionPermiso);

            // ===================== Usuario =====================
            string hojaExcelUsuario = "Usuario";
            var filasUsuario = await _excelService.LeerHojaAsync(request.Archivo, hojaExcelUsuario);

            string[] columnasEsperadasUsuario = {
                "Login", "Apellido Paterno", "Apellido Materno", "Nombres", "Mail", "Rol", "Bloqueado", "Resultado", "Mensaje"
            };

            if (!ValidarColumnasEncabezado(columnasEsperadasUsuario, filasUsuario, out string mensajeErrorUsuario))
            {
                return Response<ImportacionExcelDto>.Failure(mensajeErrorUsuario);
            }

            var listUsuarioMapeoDto = MapearUsuariosExcel(filasUsuario);
            var listUsuarioConErrores = listUsuarioMapeoDto.Where(x => x.Resultado == "Incorrecto").ToList();
            if (listUsuarioConErrores.Any())
            {
                var resumenUsuarioConErrores = ResumenImportacionUsuario(hojaExcelUsuario, columnasEsperadasUsuario, listUsuarioMapeoDto, EtapaValidacion);
                response.Hojas.Add(resumenUsuarioConErrores);
            }
            else
            {
                var listUsuarioProcesados = await ProcesarUsuarios(listUsuarioMapeoDto, request.AplicacionId, cancellationToken);
                var resumenImportacionUsuario = ResumenImportacionUsuario(hojaExcelUsuario, columnasEsperadasUsuario, listUsuarioProcesados, EtapaRegistro);
                response.Hojas.Add(resumenImportacionUsuario);
            }

            return Response<ImportacionExcelDto>.Success(response, MessageConstant.MESSAGE_IMPORT_SUCCESS);
        }


        // Metodos privados
        private async Task<List<RecursoExcelDto>> ProcesarRecursos(List<RecursoExcelDto> recursosDto, int aplicacionId, CancellationToken cancellationToken)
        {
            var codigos = recursosDto.Select(x => x.Codigo).ToHashSet();
            var codigosPadre = recursosDto
                .Where(x => !string.IsNullOrWhiteSpace(x.PerteneceA))
                .Select(x => ObtenerCodigo(x.PerteneceA))
                .ToHashSet();

            var recursosExistentes = await _unitOfWork.Repository<Recurso>()
                .GetAllAsync(x => codigos.Contains(x.Codigo) && x.AplicacionId == aplicacionId);

            var recursosPadresExistentes = await _unitOfWork.Repository<Recurso>()
                .GetAllAsync(x => codigosPadre.Contains(x.Codigo) && x.AplicacionId == aplicacionId);


            // Obtiene tipos desde parametros
            var listTipoRecurso = await _unitOfWork.Repository<Parametro>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO
                                    , cancellationToken);
            var nuevosRecursos = new List<Recurso>();

            foreach (var dto in recursosDto)
            {
                var errores = new List<string>();
                dto.Mensaje = string.Empty;

                // Verificar duplicados
                var existRecurso = await _unitOfWork.Repository<Recurso>().ExistAsync(x => x.Codigo == dto.Codigo && x.AplicacionId == aplicacionId, cancellationToken);
                if (existRecurso)
                {
                    errores.Add($"El código '{dto.Codigo}' ya existe para esa aplicación.");
                }

                var tipo = dto.Tipo.Contains('-') ? dto.Tipo.Split('-')[0].Trim() : dto.Tipo.Trim();
                var tipoRecurso = listTipoRecurso.Where(x => x.CodigoParametro == tipo).FirstOrDefault();
                if (tipoRecurso is null)
                {
                    errores.Add($"El tipo '{dto.Tipo}' no existe en la base de datos.");
                }

                var recursoPadreId = 0;
                if (!string.IsNullOrEmpty(dto.PerteneceA))
                {
                    var codigoRecursoPadre = dto.PerteneceA.Contains('-') ? dto.PerteneceA.Split('-')[0].Trim() : dto.PerteneceA.Trim();

                    var recursoPadre = await _unitOfWork.Repository<Recurso>().GetAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.Codigo == codigoRecursoPadre && x.AplicacionId == aplicacionId
                                    );
                    if (recursoPadre is null)
                    {
                        errores.Add($"El código padre '{dto.PerteneceA}' no existe en la base de datos.");
                    }
                    else
                    {
                        recursoPadreId = recursoPadre.Id;
                    }
                }

                if (errores.Count == 0)
                {
                    dto.Resultado = "Correcto";
                    var recurso = new Recurso
                    {
                        Codigo = dto.Codigo,
                        Nombre = dto.Nombre,
                        Descripcion = dto.Descripcion,
                        Orden = int.TryParse(dto.Orden, out var orden) ? orden : 0,
                        TipoRecurso = tipoRecurso.ValorEnteroParametro is not null ? (int)tipoRecurso.ValorEnteroParametro : 0,
                        RecursoPadreId = recursoPadreId == 0 ? null : recursoPadreId,
                        AplicacionId = aplicacionId,
                        Estado = 1,
                        EsEliminado = false,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "import",
                    };

                    await _unitOfWork.Repository<Recurso>().AddAsync(recurso, cancellationToken);
                }
                else
                {
                    dto.Resultado = "Incorrecto";
                    dto.Mensaje = string.Join("\n- ", errores);
                }
            }

            return recursosDto;
        }
        private bool ValidarColumnasEncabezado(string[] columnasEsperadas, List<Dictionary<string, string>> filas, out string mensaje)
        {
            mensaje = string.Empty;

            if (filas.Count == 0)
            {
                mensaje = "El archivo está vacío.";
                return false;
            }

            var encabezados = new HashSet<string>(filas[0].Keys, StringComparer.OrdinalIgnoreCase);
            var faltantes = columnasEsperadas.Where(col => !encabezados.Contains(col)).ToList();

            if (faltantes.Any())
            {
                mensaje = $"No se encontraron las siguientes columnas: {string.Join(", ", faltantes)}";
                return false;
            }

            return true;
        }
        private List<RecursoExcelDto> MapearRecursosExcel(List<Dictionary<string, string>> filas)
        {
            (string Resultado, string Mensaje) Validar(Dictionary<string, string> row)
            {
                var errores = new List<string>();

                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Codigo") ?? ""))
                    errores.Add("El código es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Tipo") ?? ""))
                    errores.Add("El tipo es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Nombre") ?? ""))
                    errores.Add("El nombre es requerido.");

                string mensaje = string.Join(" - ", errores);
                string resultado = errores.Count == 0 ? "Correcto" : "Incorrecto";

                return (resultado, mensaje);
            }

            return filas.Select(fila =>
            {
                var (resultado, mensaje) = Validar(fila);

                return new RecursoExcelDto
                {
                    Codigo = fila.GetValueOrDefault("Codigo") ?? "",
                    Tipo = fila.GetValueOrDefault("Tipo") ?? "",
                    Nombre = fila.GetValueOrDefault("Nombre") ?? "",
                    Descripcion = fila.GetValueOrDefault("Descripcion") ?? "",
                    PerteneceA = fila.GetValueOrDefault("Pertenece A") ?? "",
                    Orden = fila.GetValueOrDefault("Orden") ?? "",
                    Eliminar = fila.GetValueOrDefault("Eliminar") ?? "",
                    Resultado = resultado,
                    Mensaje = mensaje
                };
            }).ToList();
        }
        private ResumenImportacionExcelHoja ResumenImportacionRecurso(string nombreHoja, string[] columnasEsperadasRecurso, List<RecursoExcelDto> listRecursosProcesados, string etapa)
        {
            var base64 = _excelService.ReportGeneric(columnasEsperadasRecurso, listRecursosProcesados);

            var hojaRecursos = new ResumenImportacionExcelHoja()
            {
                NombreHoja = nombreHoja,
                Base64 = base64,
                TotalRegistro = listRecursosProcesados.Count(),
                TotalCorrectos = listRecursosProcesados.Where(x => x.Resultado == "Correcto").Count(),
                TotalConErrores = listRecursosProcesados.Where(x => x.Resultado == "Incorrecto").Count(),
                Etapa = etapa
            };

            return hojaRecursos;
        }
        private List<AccionExcelDto> MapearAccionesExcel(List<Dictionary<string, string>> filas)
        {
            (string Resultado, string Mensaje) Validar(Dictionary<string, string> row)
            {
                var errores = new List<string>();

                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Recurso") ?? ""))
                    errores.Add("El recurso es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Codigo") ?? ""))
                    errores.Add("El código es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Nombre") ?? ""))
                    errores.Add("El nombre es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Tipo Acción") ?? ""))
                    errores.Add("El tipo acción es requerido.");

                string mensaje = string.Join(" - ", errores);
                string resultado = errores.Count == 0 ? "Correcto" : "Incorrecto";

                return (resultado, mensaje);
            }

            return filas.Select(fila =>
            {
                var (resultado, mensaje) = Validar(fila);

                return new AccionExcelDto
                {
                    Recurso = fila.GetValueOrDefault("Recurso") ?? "",
                    Codigo = fila.GetValueOrDefault("Codigo") ?? "",
                    Nombre = fila.GetValueOrDefault("Nombre") ?? "",
                    Orden = fila.GetValueOrDefault("Orden") ?? "",
                    TipoAccion = fila.GetValueOrDefault("Tipo Acción") ?? "",
                    Eliminar = fila.GetValueOrDefault("Eliminar") ?? "",
                    Resultado = resultado,
                    Mensaje = mensaje
                };
            }).ToList();
        }
        private async Task<List<AccionExcelDto>> ProcesarAcciones(List<AccionExcelDto> accionesDto, int aplicacionId, CancellationToken cancellationToken)
        {
            var listTipoAccion = await _unitOfWork.Repository<Parametro>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.CodigoPadreParametro == ParametroConstant.TIPO_ACCION
                                    , cancellationToken);

            var nuevosAcciones = new List<Accion>();
            foreach (var dto in accionesDto)
            {
                var errores = new List<string>();
                dto.Mensaje = string.Empty;

                // Buscar recurso en BD
                var codigoRecurso = dto.Recurso.Contains('-') ? dto.Recurso.Split('-')[0].Trim() : dto.Recurso.Trim();
                var recurso = await _unitOfWork.Repository<Recurso>().GetAsync(x => x.Codigo == codigoRecurso && x.AplicacionId == aplicacionId, cancellationToken);
                if (recurso is null)
                {
                    errores.Add($"El recurso '{dto.Recurso}' no existe.");
                }
                else
                {
                    // Verificar existencia por RecursoId + Nombre
                    var existe = await _unitOfWork.Repository<Accion>().ExistAsync(
                                x => x.RecursoId == recurso.Id &&
                                x.Nombre.Trim().ToLower() == dto.Nombre.Trim().ToLower(),
                                cancellationToken);

                    if (existe)
                    {
                        errores.Add($"Ya existe una acción con el nombre '{dto.Nombre}' para el recurso '{dto.Recurso}'.");
                    }
                }

                // Buscar tipo de acción
                var tipo = dto.TipoAccion.Contains('-') ? dto.TipoAccion.Split('-')[0].Trim() : dto.TipoAccion.Trim();
                var tipoAccion = listTipoAccion.Where(x => x.CodigoParametro == tipo).FirstOrDefault();
                if (tipoAccion is null)
                {
                    errores.Add($"El tipo '{dto.TipoAccion}' no existe en la base de datos.");
                }

                if (errores.Count == 0)
                {
                    dto.Resultado = "Correcto";
                    var accion = new Accion
                    {
                        RecursoId = recurso.Id,
                        //Codigo = await _accionRepository.GenerarNuevoCodigoAsync(recurso.AplicacionId, cancellationToken),
                        Codigo = dto.Codigo,
                        Nombre = dto.Nombre,
                        Orden = int.TryParse(dto.Orden, out var orden) ? orden : 0,
                        TipoAccion = tipoAccion?.ValorEnteroParametro ?? 0,
                        Estado = 1,
                        EsEliminado = false,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "import",
                    };

                    try
                    {
                        await _unitOfWork.Repository<Accion>().AddAsync(accion, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        errores.Add($"No se pudo guardar la acción '{dto.Codigo}': {ex.Message}");
                        dto.Resultado = "Incorrecto";
                        dto.Mensaje = string.Join("\n- ", errores);
                    }
                }
                else
                {
                    dto.Resultado = "Incorrecto";
                    dto.Mensaje = string.Join("\n- ", errores);
                }
            }
            return accionesDto;
        }
        private ResumenImportacionExcelHoja ResumenImportacionAccion(string nombreHoja, string[] columnasEsperadasRecurso, List<AccionExcelDto> listAccionesProcesados, string etapa)
        {
            var base64 = _excelService.ReportGeneric(columnasEsperadasRecurso, listAccionesProcesados);

            var hojaRecursos = new ResumenImportacionExcelHoja()
            {
                NombreHoja = nombreHoja,
                Base64 = base64,
                TotalRegistro = listAccionesProcesados.Count(),
                TotalCorrectos = listAccionesProcesados.Where(x => x.Resultado == "Correcto").Count(),
                TotalConErrores = listAccionesProcesados.Where(x => x.Resultado == "Incorrecto").Count(),
                Etapa = etapa
            };

            return hojaRecursos;
        }
        private List<UsuarioExcelDto> MapearUsuariosExcel(List<Dictionary<string, string>> filas)
        {
            (string Resultado, string Mensaje) Validar(Dictionary<string, string> row)
            {
                var errores = new List<string>();

                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Login") ?? ""))
                    errores.Add("El login es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Apellido Paterno") ?? ""))
                    errores.Add("El apellido paterno es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Apellido Materno") ?? ""))
                    errores.Add("El apellido materno es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Nombres") ?? ""))
                    errores.Add("El nombres es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Rol") ?? ""))
                    errores.Add("El rol es requerido.");
                if (string.IsNullOrWhiteSpace(row.GetValueOrDefault("Bloqueado") ?? ""))
                    errores.Add("El bloqueado es requerido.");

                string mensaje = string.Join(" - ", errores);
                string resultado = errores.Count == 0 ? "Correcto" : "Incorrecto";

                return (resultado, mensaje);
            }

            return filas.Select(fila =>
            {
                string login = fila.GetValueOrDefault("Login") ?? "";
                var (resultado, mensaje) = Validar(fila);
                return new UsuarioExcelDto
                {
                    Login = fila.GetValueOrDefault("Login") ?? "",
                    ApellidoPaterno = fila.GetValueOrDefault("Apellido Paterno") ?? "",
                    ApellidoMaterno = fila.GetValueOrDefault("Apellido Materno") ?? "",
                    Nombres = fila.GetValueOrDefault("Nombres") ?? "",
                    Mail = fila.GetValueOrDefault("Mail") ?? "",
                    Rol = fila.GetValueOrDefault("Rol") ?? "",
                    Bloqueado = fila.GetValueOrDefault("Bloqueado") ?? "",
                    Resultado = resultado,
                    Mensaje = mensaje
                };
            }).ToList();
        }
        private async Task<List<UsuarioExcelDto>> ProcesarUsuarios(List<UsuarioExcelDto> usuariosDto, int aplicacionId, CancellationToken cancellationToken)
        {

            var aplicacion = await _unitOfWork.Repository<Aplicacion>().FindByIdAsync(aplicacionId, cancellationToken);

            var codigos = usuariosDto.Select(x => x.Login).ToHashSet();

            var usuarioExistentes = await _unitOfWork.Repository<Usuario>()
                .GetAllAsync(x => x.EmpresaId == aplicacion.EmpresaId && codigos.Contains(x.Login), cancellationToken);

            var loginsExistentes = new HashSet<string>(
                            usuarioExistentes.Select(u => u.Login),
                            StringComparer.OrdinalIgnoreCase);

            var listTipoMFA = await _unitOfWork.Repository<Parametro>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.CodigoPadreParametro == ParametroConstant.TIPO_MFA
                                        , cancellationToken
                                    );

            var listRol = await _unitOfWork.Repository<Rol>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.EmpresaId == aplicacion.EmpresaId
                                    , cancellationToken);

            var nuevosUsuarios = new List<Usuario>();
            foreach (var dto in usuariosDto)
            {
                var errores = new List<string>();
                dto.Mensaje = string.Empty;

                if (loginsExistentes.Contains(dto.Login))
                {
                    errores.Add($"El login '{dto.Login}' ya existe en la base de datos.");
                }
                else if (await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.EmpresaId == aplicacion.EmpresaId && u.Login == dto.Login, cancellationToken))
                {
                    errores.Add($"El login '{dto.Login}' ya existe en la base de datos.");
                    loginsExistentes.Add(dto.Login);
                }

                if (errores.Count == 0)
                {
                    dto.Resultado = "Correcto";
                    var usuario = new Usuario
                    {
                        EmpresaId = aplicacion.EmpresaId,
                        Login = dto.Login,
                        Nombres = dto.Nombres,
                        ApellidoPaterno = dto.ApellidoPaterno,
                        ApellidoMaterno = dto.ApellidoMaterno,
                        NumeroDocumento = "01010101",
                        Correo = dto.Mail,
                        ContraseniaHash = "AQAAAAIAAYagAAAAEJRBV4wRwGaQuCBm/HmSUfPtqkrPYEVQFcA2RAJKxyAuTV+MkVO2aaFogwg80W4/MQ==",
                        MfaHabilitado = false,
                        TipoMFA = 0,
                        Estado = dto.Bloqueado == "NO" ? (byte)1 : (byte)0,
                        EsEliminado = false,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "import",
                    };
                    try
                    {
                        await _unitOfWork.Repository<Usuario>().AddAsync(usuario, cancellationToken);
                        loginsExistentes.Add(dto.Login);

                    }
                    catch (Exception ex)
                    {
                        errores.Add($"Error: No se pudo guardar el usuario '{dto.Login}': {ex.Message}");
                        dto.Resultado = "Incorrecto";
                        dto.Mensaje = string.Join("\n- ", errores);
                    }

                    // =============== Asignacion Usuario Rol ======================
                    if (!string.IsNullOrEmpty(dto.Rol))
                    {
                        // Obtener ID ROL
                        var codigoRol = dto.Rol.Split("-", 2)[0].Trim() ?? string.Empty;
                        var rol = listRol.Where(x => x.Codigo == codigoRol).FirstOrDefault();

                        if (rol is not null)
                        {
                            // Verificar si existe asignacion 
                            var existUsuarioRol = await _unitOfWork.Repository<UsuarioRol>().ExistAsync(u => u.UsuarioId == usuario.Id
                                                    && u.RolId == rol.Id, cancellationToken);
                            if (!existUsuarioRol)
                            {
                                var fechaActual = DateTime.Now;

                                var nuevoUsuarioRol = new UsuarioRol()
                                {
                                    UsuarioId = usuario.Id,
                                    RolId = rol.Id,
                                    FechaAsignacion = fechaActual,
                                    FechaInicio = fechaActual,
                                    FechaExpiracion = null,
                                    FechaCreacion = fechaActual,
                                    UsuarioCreacion = "import"
                                };

                                try
                                {
                                    await _unitOfWork.Repository<UsuarioRol>().AddAsync(nuevoUsuarioRol, cancellationToken);
                                }
                                catch (Exception ex)
                                {
                                    errores.Add($"Error: No se pudo guardar la asignacion Usuario - Rol '{dto.Rol}': {ex.Message}");
                                    dto.Resultado = "Incorrecto";
                                    dto.Mensaje = string.Join("\n- ", errores);
                                }
                            }
                        }
                    }
                }
                else
                {
                    dto.Resultado = "Incorrecto";
                    dto.Mensaje = string.Join("\n- ", errores);
                }
            }
            return usuariosDto;
        }
        private ResumenImportacionExcelHoja ResumenImportacionUsuario(string nombreHoja, string[] columnasEsperadas, List<UsuarioExcelDto> listUsuarioProcesados, string etapa)
        {
            var base64 = _excelService.ReportGeneric(columnasEsperadas, listUsuarioProcesados);

            var hojaResumen = new ResumenImportacionExcelHoja()
            {
                NombreHoja = nombreHoja,
                Base64 = base64,
                TotalRegistro = listUsuarioProcesados.Count(),
                TotalCorrectos = listUsuarioProcesados.Where(x => x.Resultado == "Correcto").Count(),
                TotalConErrores = listUsuarioProcesados.Where(x => x.Resultado == "Incorrecto").Count(),
                Etapa = etapa
            };

            return hojaResumen;
        }
        private async Task<List<PermisoExcelDto>> ProcesarPermisos(List<PermisoExcelDto> permisosDto, int empresaId, int aplicacionId, CancellationToken cancellationToken)
        {
            var nuevosAcciones = new List<Accion>();

            var listRolExcel = new List<string>();
            if (permisosDto.Count > 0)
            {
                var listRolesBD = await _unitOfWork.Repository<Rol>().GetAllAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.EmpresaId == empresaId
                                    , cancellationToken);

                var nuevosPermisos = new List<Permiso>();
                foreach (var item in permisosDto)
                {
                    var errores = new List<string>();

                    var recursoAccion = item.RecursoAccion.Split("/");

                    // Obtener la acción
                    var datoRecurso = recursoAccion[0].Trim() ?? "";
                    var datoAccion = recursoAccion[1].Trim() ?? "";

                    var codigoRecurso = datoRecurso.Split("-", 2)[0].Trim();
                    var nombreRecurso = datoRecurso.Split("-", 2)[1].Trim();
                    var nombreAccion = datoAccion.Split("-", 2)[1].Trim();

                    // Recuperar el id del recurso
                    var recursoBD = await _unitOfWork.Repository<Recurso>().GetAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.AplicacionId == aplicacionId
                                            && x.Codigo == codigoRecurso
                                    //&& x.Nombre == nombreRecurso
                                    , cancellationToken);

                    if (recursoBD is null)
                    {
                        errores.Add($"El recurso '{datoRecurso}' no existe en la base de datos.");
                        continue;
                    }

                    // Recuperar el id de la accion
                    var accionBD = await _unitOfWork.Repository<Accion>().GetAsync(
                                        x => !x.EsEliminado && x.Estado > 0 && x.RecursoId == recursoBD.Id
                                            && x.Nombre == nombreAccion
                                    , cancellationToken);

                    if (accionBD is null)
                    {
                        errores.Add($"La accion '{datoAccion}' no existe en la base de datos.");
                        continue;
                    }

                    // Obtener roles del excel que tienen X
                    var listPermisosRoles = item.Permisos
                        .Where(kvp => !string.Equals(kvp.Key, "Recurso - Acción", StringComparison.OrdinalIgnoreCase) &&
                            kvp.Value?.ToUpper().Trim() == "X"
                        )
                        .Select(kvp => kvp.Key)
                        .ToList();

                    var listCodigoRol = listPermisosRoles
                        .Select(codigoRol => codigoRol.Split("-").Length == 2 ? codigoRol.Split("-")[0].Trim() : codigoRol.Trim())
                        .Distinct()
                        .ToList();

                    var listPermisosNuevos = new List<Permiso>();

                    // Recuperar el id del rol
                    foreach (var codigoRol in listCodigoRol)
                    {
                        var rol = listRolesBD.Where(x => x.Codigo == codigoRol).FirstOrDefault();
                        if (rol is null)
                        {
                            errores.Add($"El rol '{codigoRol}' no existe en la base de datos.");
                            continue;
                        }

                        // Verifiar si ya existe el permiso accionid y rolid
                        bool existPermiso = await _unitOfWork.Repository<Permiso>().ExistAsync(
                                        x => x.AccionId == accionBD.Id && x.RolId == rol.Id
                                    , cancellationToken);
                        if (existPermiso)
                        {
                            errores.Add($"La acción ya tiene asignada el rol '{codigoRol}'");
                            continue;
                        }

                        var nuevoPermiso = new Permiso()
                        {
                            AccionId = accionBD.Id,
                            RolId = rol.Id,
                            FechaCreacion = DateTime.Now,
                            UsuarioCreacion = "import",
                        };

                        listPermisosNuevos.Add(nuevoPermiso);
                    }

                    if (errores.Count == 0)
                    {
                        item.Resultado = "Correcto";
                        if (listPermisosNuevos.Any())
                        {
                            try
                            {
                                await _unitOfWork.Repository<Permiso>().AddRangeAsync(listPermisosNuevos, cancellationToken);
                            }
                            catch (Exception ex)
                            {
                                errores.Add($"Error: No se pudo guardar el permiso '{item.RecursoAccion}': {ex.Message}");
                                item.Resultado = "Incorrecto";
                                item.Mensaje = string.Join("\n- ", errores);
                            }
                        }
                    }
                    else
                    {
                        item.Resultado = "Incorrecto";
                        item.Mensaje = string.Join("\n- ", errores);
                    }


                }


            }

            return permisosDto;
        }
        private ResumenImportacionExcelHoja ResumenImportacionPermiso(string nombreHoja, string[] columnasEsperadasRecurso, List<PermisoExcelDto> listAccionesProcesados, string etapa)
        {

            var rolesUnicos = listAccionesProcesados
                       .SelectMany(dto => dto.Permisos?.Keys ?? Enumerable.Empty<string>())
                       .Distinct()
                       .OrderBy(x => x)
                       .ToArray();

            var headers = new string[] { }
                        .Concat(rolesUnicos)
                        .ToArray();
            headers = headers.Concat(new string[] { "Resultado", "Mensaje" }).ToArray();

            var base64 = _excelService.ReportGenericRoles(headers, listAccionesProcesados);

            var hojaRecursos = new ResumenImportacionExcelHoja()
            {
                NombreHoja = nombreHoja,
                Base64 = base64,
                TotalRegistro = listAccionesProcesados.Count(),
                TotalCorrectos = listAccionesProcesados.Where(x => x.Resultado == "Correcto").Count(),
                TotalConErrores = listAccionesProcesados.Where(x => x.Resultado == "Incorrecto").Count(),
                Etapa = etapa
            };

            return hojaRecursos;
        }
        private string ObtenerCodigo(string entrada)
        {
            return entrada?.Split('-')[0].Trim() ?? "";
        }


    }
}
