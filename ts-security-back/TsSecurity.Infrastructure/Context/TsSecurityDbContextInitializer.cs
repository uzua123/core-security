using Microsoft.EntityFrameworkCore;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context
{
    // Clase para inicializar la base de datos
    public interface IDatabaseInitializer
    {
        Task InitializeAsync();
    }

    public class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly TsSecurityDbContext _context;

        public DatabaseInitializer(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync()
        {
            // Asegúrate de que la base de datos esté creada y migra si es necesario
            //await _context.Database.MigrateAsync();
            if (!_context.Parametro.Any(p => p.CodigoParametro == "ESTADO"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "ESTADO", NombreParametro = "ESTADO", DescripcionParametro = "ESTADO", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Activo", DescripcionParametro = "Activo", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "ESTADO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Inactivo", DescripcionParametro = "Inactivo", ValorParametro = "0", ValorEnteroParametro = 0, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "ESTADO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                    );
                _context.SaveChanges();
            }
            if (!_context.Parametro.Any(p => p.CodigoParametro == "TIPO_MFA"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "TIPO_MFA", NombreParametro = "TIPO_MFA", DescripcionParametro = "TIPO_MFA", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Authenticator", DescripcionParametro = "Authenticator", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = true, CodigoPadreParametro = "TIPO_MFA", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Email", DescripcionParametro = "Email", ValorParametro = "2", ValorEnteroParametro = 2, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_MFA", Estado = 0, EsEliminado = true, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "SMS", DescripcionParametro = "SMS", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_MFA", Estado = 0, EsEliminado = true, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }
            if (!_context.Parametro.Any(p => p.CodigoParametro == "MOTIVO_RESTRICCION"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "MOTIVO_RESTRICCION", NombreParametro = "TIPO_MFA", DescripcionParametro = "TIPO_MFA", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Descando médico", DescripcionParametro = "Descando médico", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "MOTIVO_RESTRICCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Permiso", DescripcionParametro = "Permiso", ValorParametro ="2", ValorEnteroParametro = 2, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "MOTIVO_RESTRICCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Vacaciones", DescripcionParametro = "Vacaciones", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "MOTIVO_RESTRICCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = null, NombreParametro = "Licencia", DescripcionParametro = "Licencia", ValorParametro = "4", ValorEnteroParametro = 4, OrdenParametro = 4, PorDefectoParametro = false, CodigoPadreParametro = "MOTIVO_RESTRICCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }
            if (!_context.Parametro.Any(p => p.CodigoParametro == "TIPO_RECURSO"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "TIPO_RECURSO", NombreParametro = "TIPO_RECURSO", DescripcionParametro = "TIPO_RECURSO", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "01", NombreParametro = "Menú", DescripcionParametro = "pi pi-bars", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_RECURSO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "02", NombreParametro = "Formulario", DescripcionParametro = "pi pi-file-edit", ValorParametro = "2", ValorEnteroParametro = 2, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_RECURSO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "03", NombreParametro = "Botón", DescripcionParametro = "pi pi-circle", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_RECURSO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "04", NombreParametro = "Toolbar", DescripcionParametro = "pi pi-sliders-h", ValorParametro = "4", ValorEnteroParametro = 4, OrdenParametro = 4, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_RECURSO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "05", NombreParametro = "Página", DescripcionParametro = "pi pi-globe", ValorParametro = "5", ValorEnteroParametro = 5, OrdenParametro = 5, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_RECURSO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }
            if (!_context.Parametro.Any(p => p.CodigoParametro == "TIPO_ACCION"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "TIPO_ACCION", NombreParametro = "TIPO_ACCION", DescripcionParametro = "TIPO_ACCION", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "01", NombreParametro = "Consulta", DescripcionParametro = "Consulta", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_ACCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "02", NombreParametro = "Modificación", DescripcionParametro = "Modificación", ValorParametro = "2", ValorEnteroParametro = 2, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_ACCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "03", NombreParametro = "Creación", DescripcionParametro = "Creación", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_ACCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "04", NombreParametro = "Eliminación", DescripcionParametro = "Eliminación", ValorParametro = "4", ValorEnteroParametro = 4, OrdenParametro = 4, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_ACCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "05", NombreParametro = "Proceso", DescripcionParametro = "Proceso", ValorParametro = "5", ValorEnteroParametro = 5, OrdenParametro = 5, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_ACCION", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }

            if (!_context.Parametro.Any(p => p.CodigoParametro == "TIPO_DOCUMENTO"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "TIPO_DOCUMENTO", NombreParametro = "TIPO_DOCUMENTO", DescripcionParametro = "TIPO_DOCUMENTO", ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "01", NombreParametro = "DNI", DescripcionParametro = "DNI", ValorParametro = "1", ValorEnteroParametro = 1, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_DOCUMENTO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "02", NombreParametro = "Carnet", DescripcionParametro = "Carnet", ValorParametro = "2", ValorEnteroParametro = 2, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_DOCUMENTO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "03", NombreParametro = "Pasaporte", DescripcionParametro = "Pasaporte", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "TIPO_DOCUMENTO", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }

            if (!_context.Parametro.Any(p => p.CodigoParametro == "CONFIG_SEGURIDAD"))
            {
                var now = DateTime.Now;
                _context.Parametro.AddRange(
                    new Parametro { CodigoParametro = "CONFIG_SEGURIDAD", NombreParametro = "Configuración de Seguridad", DescripcionParametro = "Grupo principal de parámetros de seguridad del sistema.",ValorParametro = null, ValorEnteroParametro = null, OrdenParametro = 0, PorDefectoParametro = false, CodigoPadreParametro = null, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "MAX_INTENTOS_LOGIN", NombreParametro = "Máximo Intentos de Inicio de Sesión", DescripcionParametro = "Cantidad máxima de intentos fallidos permitidos para iniciar sesión antes de bloquear la cuenta", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 1, PorDefectoParametro = false, CodigoPadreParametro = "CONFIG_SEGURIDAD", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "MAX_INTENTOS_MFA", NombreParametro = "Máximo Intentos de Autenticación MFA", DescripcionParametro = "Cantidad máxima de intentos fallidos permitidos para validar el código de autenticación MFA", ValorParametro = "3", ValorEnteroParametro = 3, OrdenParametro = 2, PorDefectoParametro = false, CodigoPadreParametro = "CONFIG_SEGURIDAD", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" },
                    new Parametro { CodigoParametro = "CODIGO_SEGURIDAD_MINUTOS",
                        NombreParametro = "Tiempo de Expiración de Código de Seguridad",
                        DescripcionParametro = "Tiempo en minutos de código de seguridad enviado por correo para establecer o recuperar la contrasenia",
                        ValorParametro = "5", ValorEnteroParametro = 5, OrdenParametro = 3, PorDefectoParametro = false, CodigoPadreParametro = "CONFIG_SEGURIDAD", Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "ADMIN" }
                );
                _context.SaveChanges();
            }

            if (!_context.Empresa.Any())
            {
                var empresa = new Empresa { Codigo = "000001",RazonSocial = "TeamSoft", Estado = 1, EsEliminado = false, FechaCreacion = DateTime.Now, UsuarioCreacion = "admin" };
                _context.Empresa.Add(empresa);
                await _context.SaveChangesAsync();
            }

            if (!_context.Aplicacion.Any())
            {
                var aplicacion = new Aplicacion { Codigo = "000001",EmpresaId = _context.Empresa.First().Id, Nombre = "Ts Security", Descripcion = "Módulo de seguridad de Team Soft", Version = "1.0", Estado = 1, EsEliminado = false, FechaCreacion = DateTime.Now, UsuarioCreacion = "admin" };
                _context.Aplicacion.Add(aplicacion);
                await _context.SaveChangesAsync();
            }

            if (!_context.Recurso.Any())
            {
                var now = DateTime.Now;
                var menus = new List<Recurso>();

                // ID de aplicación (ajusta si lo necesitas)
                int aplicacionId = 1;

                // Menú Padre: INICIO
                var inicioMenu = new Recurso
                {
                    AplicacionId = aplicacionId,
                    Codigo = "000001",
                    Nombre = "inicio",
                    Descripcion = "Inicio",
                    TipoRecurso = 1,
                    EnlaceEnrutador = null,
                    RecursoPadreId = null,
                    Orden = 1,
                    Estado = 1,
                    EsEliminado = false,
                    FechaCreacion = now,
                    UsuarioCreacion = "admin"
                };
                menus.Add(inicioMenu);

                // Hijos de INICIO
                menus.Add(new Recurso
                {
                    AplicacionId = aplicacionId,
                    Codigo = "000002",
                    Nombre = "dashboard",
                    Descripcion = "Dashboard",
                    TipoRecurso = 1,
                    EnlaceEnrutador = "/",
                    RecursoPadre = inicioMenu,
                    Orden = 1,
                    Estado = 1,
                    EsEliminado = false,
                    FechaCreacion = now,
                    UsuarioCreacion = "admin"
                });

                // Menú Padre: CONFIGURACIÓN
                var configMenu = new Recurso
                {
                    AplicacionId = aplicacionId,
                    Codigo = "000003",
                    Nombre = "configuración",
                    Descripcion = "Configuración",
                    TipoRecurso = 1,
                    EnlaceEnrutador = null,
                    RecursoPadreId = null,
                    Orden = 2,
                    Estado = 1,
                    EsEliminado = false,
                    FechaCreacion = now,
                    UsuarioCreacion = "admin"
                };
                menus.Add(configMenu);

                // Hijos de CONFIGURACIÓN
                var children = new[]
                {
                    new { Codigo = "000004", Nombre = "empresas", Descripcion = "Empresas", Icono = "pi pi-building", TipoRecurso = 1, Ruta = "/configuracion/empresas", Orden = 1 },
                    new { Codigo = "000005", Nombre = "aplicaciones", Descripcion = "Aplicaciones", Icono = "pi pi-th-large", TipoRecurso = 1, Ruta = "/configuracion/aplicaciones", Orden = 2 },
                    new { Codigo = "000006", Nombre = "recursos", Descripcion = "Recursos", Icono = "pi pi-bars", TipoRecurso = 1, Ruta = "/configuracion/recursos", Orden = 3 },
                    new { Codigo = "000007", Nombre = "acciones", Descripcion = "Acciones", Icono = "pi pi-bars", TipoRecurso = 1, Ruta = "/configuracion/acciones", Orden = 4 },
                    new { Codigo = "000008", Nombre = "roles", Descripcion = "Roles", Icono = "pi pi-id-card", TipoRecurso = 1, Ruta = "/configuracion/roles", Orden = 5 },
                    new { Codigo = "000009", Nombre = "permisos", Descripcion = "Asignación de permiso a rol", Icono = "pi pi-share-alt", TipoRecurso = 1, Ruta = "/configuracion/permisos", Orden = 6 },
                    new { Codigo = "000010", Nombre = "usuarios", Descripcion = "Usuarios", Icono = "pi pi-users", TipoRecurso = 1, Ruta = "/configuracion/usuarios", Orden = 7 },
                    new { Codigo = "000011", Nombre = "restriccion-accesos", Descripcion = "Restricción de accesos", Icono = "pi pi-user-edit", TipoRecurso = 2, Ruta = "/configuracion/usuarios/{id}/restriccion-accesos", Orden = 8 },
                    new { Codigo = "000012", Nombre = "asignacion-rol-usuario", Descripcion = "Asignación de rol a usuario", Icono = "pi pi-user-edit", TipoRecurso = 1, Ruta = "/configuracion/asignacion-rol-usuario", Orden = 9 },
                    new { Codigo = "000013", Nombre = "exportar-importar", Descripcion = "Exportar / Importar", Icono = "pi pi-bars", TipoRecurso = 1, Ruta = "/configuracion/exportar-importar", Orden = 10 }
                };



                foreach (var item in children)
                {
                    menus.Add(new Recurso
                    {
                        AplicacionId = aplicacionId,
                        Codigo = item.Codigo,
                        Nombre = item.Nombre,
                        Descripcion = item.Descripcion,
                        TipoRecurso = item.TipoRecurso,
                        EnlaceEnrutador = item.Ruta,
                        RecursoPadre = configMenu,
                        Orden = item.Orden,
                        Estado = 1,
                        EsEliminado = false,
                        FechaCreacion = now,
                        UsuarioCreacion = "admin"
                    });
                }

                // Inserta en la BD
                _context.Recurso.AddRange(menus);
                await _context.SaveChangesAsync();
            }

            if (!_context.Accion.Any())
            {
                var now = DateTime.Now;
                _context.Accion.AddRange(
                    // RecursoId: 3
                    new Accion { Codigo = "000001", Nombre = "Consultar", Orden = 1, TipoAccion = 1, RecursoId = 3, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 4
                    new Accion { Codigo = "000002", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 4, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000003", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 4, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000004", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 4, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 5
                    new Accion { Codigo = "000005", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 5, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000006", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 5, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000007", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 5, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 6
                    new Accion { Codigo = "000008", Nombre = "Administrar", Orden = 1, TipoAccion = 3, RecursoId = 6, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 7
                    new Accion { Codigo = "000009", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 7, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000010", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 7, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000011", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 7, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 8
                    new Accion { Codigo = "000012", Nombre = "Editar", Orden = 1, TipoAccion = 2, RecursoId = 8, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000013", Nombre = "Eliminar", Orden = 2, TipoAccion = 4, RecursoId = 8, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000014", Nombre = "Crear", Orden = 3, TipoAccion = 3, RecursoId = 8, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000015", Nombre = "Buscar", Orden = 4, TipoAccion = 1, RecursoId = 8, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 9
                    new Accion { Codigo = "000016", Nombre = "Asignar", Orden = 1, TipoAccion = 3, RecursoId = 9, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000017", Nombre = "Crear", Orden = 2, TipoAccion = 3, RecursoId = 9, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000018", Nombre = "Editar", Orden = 3, TipoAccion = 2, RecursoId = 9, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000019", Nombre = "Eliminar", Orden = 4, TipoAccion = 4, RecursoId = 9, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 10
                    new Accion { Codigo = "000020", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 10, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000021", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 10, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000022", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 10, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 11
                    new Accion { Codigo = "000023", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 11, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000024", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 11, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000025", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 11, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 12
                    new Accion { Codigo = "000026", Nombre = "Crear", Orden = 1, TipoAccion = 3, RecursoId = 12, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000027", Nombre = "Editar", Orden = 2, TipoAccion = 2, RecursoId = 12, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000028", Nombre = "Eliminar", Orden = 3, TipoAccion = 4, RecursoId = 12, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },

                    // RecursoId: 13
                    new Accion { Codigo = "000029", Nombre = "Exportar", Orden = 1, TipoAccion = 3, RecursoId = 13, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" },
                    new Accion { Codigo = "000030", Nombre = "Importar", Orden = 2, TipoAccion = 2, RecursoId = 13, Estado = 1, EsEliminado = false, FechaCreacion = now, UsuarioCreacion = "Sistema" }
                );

                _context.SaveChanges();
            }

            if (!_context.Rol.Any())
            {
                var aplicacionId = _context.Empresa.First().Id;
                _context.Rol.Add(new Rol { EmpresaId = aplicacionId,Codigo = "000001", Nombre = "Administrador", Descripcion = "Rol con todos los permisos", Estado = 1, EsEliminado = false, FechaCreacion = DateTime.Now, UsuarioCreacion = "admin" });
                await _context.SaveChangesAsync();
            }

            if (!_context.Usuario.Any())
            {
                var empresaId = _context.Empresa.First().Id;

                var usuario = new Usuario
                {
                    EmpresaId = empresaId,
                    TipoDocumento = 1,
                    Login = "admin",
                    Nombres = "Admin",
                    ApellidoPaterno = "Principal",
                    ApellidoMaterno = "Sistema",
                    NumeroDocumento = "00000000",
                    Correo = "admin@gmail.com",
                    ContraseniaHash = "AQAAAAIAAYagAAAAEJRBV4wRwGaQuCBm/HmSUfPtqkrPYEVQFcA2RAJKxyAuTV+MkVO2aaFogwg80W4/MQ==",
                    UsarMFA = false,
                    MfaHabilitado = false,
                    TipoMFA = 0,
                    IntentosFallidosMFA = 0,
                    Estado = 1,
                    EsEliminado = false,
                    FechaCreacion = DateTime.Now,
                    UsuarioCreacion = "admin"
                };

                _context.Usuario.Add(usuario);
                await _context.SaveChangesAsync();
            }

            if (!_context.UsuarioRol.Any())
            {
                var usuarioId = _context.Usuario.First().Id;
                var rolId = _context.Rol.First().Id;
                var now = DateTime.Now;
                _context.UsuarioRol.Add(new UsuarioRol { UsuarioId = usuarioId, RolId = rolId, FechaAsignacion = now, FechaInicio = now, FechaExpiracion = null, FechaCreacion = now, UsuarioCreacion = "admin" });
                await _context.SaveChangesAsync();
            }

            if (!_context.Permiso.Any())
            {
                var rol = await _context.Rol.FirstOrDefaultAsync(r => r.Codigo == "000001");
                if (rol == null) return;

                var now = DateTime.Now;
                var permisos = _context.Accion
                    .Where(a => a.Estado == 1 && !a.EsEliminado)
                    .Select(a => new Permiso
                    {
                        AccionId = a.Id,
                        RolId = rol.Id,
                        FechaCreacion = now,
                        UsuarioCreacion = "admin"
                    })
                    .ToList();

                _context.Permiso.AddRange(permisos);
                await _context.SaveChangesAsync();
            }
        }
    }
}