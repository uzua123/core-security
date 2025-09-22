using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Importacion;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class ExcelService : IExcelService
    {

        public ExcelService() { }

        public string generarExcelSistema(
            string empresa,
            string aplicacion,
            List<ExportarExcelRecursoDto> listRecurso,
            string[] cabeceraRecurso,
            List<ExportarExcelTipoRecursoDto> listTipoRecurso,
            List<ExportarExcelAccionDto> listAccion,
            string[] columnasEsperadasAccion,
            List<ExportarExcelTipoAccionDto> listTipoAccion,
            List<ExportarExcelUsuarioDto> listUsuario,
            string[] columnasEsperadasUsuario,
            List<ExportarExcelRolDto> listRol,
            List<ExportarExcelPermisoMatrizDto> listPermiso,
            string[] columnasEsperadasPermiso
        )
        {
            //string rutaPlantilla = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "PlantillaTsSecurity.xlsm");
            var folderPlantilla = Path.Combine(Directory.GetCurrentDirectory(), "Utils", "Templates", "Excel");
            var rutaPlantilla = Path.Combine(folderPlantilla, "PlantillaTsSecurity.xlsm");

            var folderExportExcel = Path.Combine(Directory.GetCurrentDirectory(), "Utils", "Export", "Excel");
            Directory.CreateDirectory(folderExportExcel);

            string nombreArchivo = DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsm";
            var rutaPlantillaCopia = Path.Combine(folderExportExcel, nombreArchivo);

            // Copiar archivo plantilla a carpeta export (sobrescribe si existe)
            File.Copy(rutaPlantilla, rutaPlantillaCopia, overwrite: true);

            if (!File.Exists(rutaPlantillaCopia))
                return string.Empty;

            var listEstadoEliminar = new List<string> { "SI", "NO" };

            using (var wb = new XLWorkbook(rutaPlantillaCopia))
            {
                // ===================== SECCIÓN: INDICACIONES =====================
                var wsIndicacion = wb.Worksheet("Indicaciones") ?? throw new InvalidOperationException("Hoja 'Recurso' no encontrada.");
                wsIndicacion.Cell("B2").Value = empresa;
                wsIndicacion.Cell("B3").Value = aplicacion;

                // Proteger la hoja con contraseña opcional
                wsIndicacion.Protect("tssecurity");

                // ===================== SECCIÓN: RECURSOS =====================
                var wsRecurso = wb.Worksheet("Recurso") ?? throw new InvalidOperationException("Hoja 'Recurso' no encontrada.");
                var maxRows = listRecurso.Count + 500;
                wsRecurso.Range($"A2:{GetColumnLetter(cabeceraRecurso.Length)}{maxRows}").Clear(XLClearOptions.Contents);

                for (int i = 0; i < listRecurso.Count; i++)
                {
                    var row = i + 2;
                    var recurso = listRecurso[i];
                    wsRecurso.Cell(row, 1).Value = recurso.Codigo;
                    wsRecurso.Cell(row, 2).Value = recurso.Tipo;
                    wsRecurso.Cell(row, 3).Value = recurso.Nombre;
                    wsRecurso.Cell(row, 4).Value = recurso.Descripcion;
                    wsRecurso.Cell(row, 5).Value = recurso.PerteneceA;
                    wsRecurso.Cell(row, 6).Value = recurso.Orden;
                    wsRecurso.Cell(row, 7).Value = recurso.Eliminar;
                    wsRecurso.Range(row, 1, row, cabeceraRecurso.Length).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
                }

                // Hacer que las columnas C, D, E sean responsivas (ajustar ancho automáticamente)
                wsRecurso.Column(3).AdjustToContents(); // Columna C - Nombre
                wsRecurso.Column(4).AdjustToContents(); // Columna D - Descripción
                wsRecurso.Column(5).AdjustToContents(); // Columna E - PerteneceA              

                // Bloquear/desbloquear columnas
                wsRecurso.Columns(1, 10).Style.Protection.Locked = false; // Desbloquear columnas 1 a 10
                int lastColumnUsed = wsRecurso.LastColumnUsed().ColumnNumber();
                if (lastColumnUsed < 11) lastColumnUsed = 11;
                wsRecurso.Columns(11, lastColumnUsed).Style.Protection.Locked = true; // Bloquear columnas 11 en adelante

                // Bloquear la fila 1 encabezados
                wsRecurso.Row(1).Style.Protection.Locked = true;

                // Proteger la hoja con contraseña opcional
                wsRecurso.Protect("tssecurity");

                // ===================== SECCIÓN: ACCIONES =====================
                var wsAccion = wb.Worksheet("Accion") ?? throw new InvalidOperationException("Hoja 'Accion' no encontrada.");
                maxRows = listAccion.Count + 500;
                wsAccion.Range($"A2:{GetColumnLetter(columnasEsperadasAccion.Length)}{maxRows}").Clear(XLClearOptions.Contents);

                for (int i = 0; i < listAccion.Count; i++)
                {
                    var row = i + 2;
                    var accion = listAccion[i];
                    wsAccion.Cell(row, 1).Value = accion.Recurso;
                    wsAccion.Cell(row, 2).Value = accion.Codigo;
                    wsAccion.Cell(row, 3).Value = accion.Nombre;
                    wsAccion.Cell(row, 4).Value = accion.Orden;
                    wsAccion.Cell(row, 5).Value = accion.TipoAccion;
                    wsAccion.Cell(row, 6).Value = accion.Eliminar;
                    wsAccion.Cell(row, 7).Value = accion.Resultado;
                    wsAccion.Cell(row, 8).Value = accion.Mensaje;
                    wsAccion.Range(row, 1, row, columnasEsperadasAccion.Length).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
                }

                // Hacer que las columnas C y D sean responsivas (ajustar ancho automáticamente)
                wsAccion.Column(3).AdjustToContents(); // Columna C - Nombre
                wsAccion.Column(4).AdjustToContents(); // Columna D - Orden

                // Bloquear/desbloquear columnas - DESDE COLUMNA I (9) EN ADELANTE
                wsAccion.Columns(1, 8).Style.Protection.Locked = false; // Desbloquear columnas A hasta H
                int lastColumnUsedAccion = wsAccion.LastColumnUsed().ColumnNumber();
                if (lastColumnUsedAccion < 9) lastColumnUsedAccion = 9; // Mínimo columna I
                wsAccion.Columns(9, lastColumnUsedAccion).Style.Protection.Locked = true; // Bloquear desde columna I en adelante

                // Bloquear la fila 1 encabezados
                wsAccion.Row(1).Style.Protection.Locked = true;

                // Ocultar columna J
                wsAccion.Column("J").Hide();

                // Proteger la hoja con contraseña
                wsAccion.Protect("tssecurity");

                // ===================== SECCIÓN: PERMISOS =====================
                var wsPermiso = wb.Worksheet("Permiso") ?? throw new InvalidOperationException("Hoja 'Permiso' no encontrada.");

                // Limpia desde fila 4 (encabezados de roles) y fila 5 (datos)
                //maxRows = listPermiso.Count + 500;
                //wsPermiso.Range($"A4:{GetColumnLetter(columnasEsperadasPermiso.Length)}{maxRows}").Clear(XLClearOptions.Contents);


                // Encabezado en fila 4
                for (int i = 0; i < columnasEsperadasPermiso.Length; i++)
                {
                    var cell = wsPermiso.Cell(4, i + 1);
                    cell.Value = columnasEsperadasPermiso[i];
                    cell.Style = GetStyleHeaders(XLAlignmentHorizontalValues.Left);

                    // Rotar solo las columnas de roles
                    if (i > 0 &&
                        !columnasEsperadasPermiso[i].Equals("Resultado", StringComparison.OrdinalIgnoreCase) &&
                        !columnasEsperadasPermiso[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                    {
                        cell.Style.Alignment.SetTextRotation(90);

                    }
                }


                // Llenar datos desde fila 5
                for (int i = 0; i < listPermiso.Count; i++)
                {
                    var permiso = listPermiso[i];
                    var row = i + 5;

                    //wsPermiso.Cell(row, 1).Value = permiso.RecursoAccion;

                    // Llenar cada permiso por rol
                    for (int j = 0; j < permiso.Roles.Count; j++)
                    {
                        wsPermiso.Cell(row, j + 2).Value = permiso.Roles[j].TienePermiso;
                        wsPermiso.Cell(row, j + 2).Style.Protection.Locked = false;
                    }

                    wsPermiso.Range(row, 1, row, columnasEsperadasPermiso.Length)
                             .Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
                }

                wsPermiso.Columns().AdjustToContents();

                // Establecer ancho fijo en columna A
                wsPermiso.Column(1).Width = 60;

                wsPermiso.Cell("A3").Style.Protection.Locked = false; // Desplegable
                wsPermiso.Cell("B3").Style.Protection.Locked = false; // Botón macro

                // Bloquear encabezados (fila 4) y columnas fijas (columna A)
                //wsPermiso.Row(4).Style.Protection.Locked = true; // Encabezados
                wsPermiso.Column(1).Style.Protection.Locked = false; // Columna A (Recursos/Acciones)

                // Proteger la hoja con contraseña
                //wsPermiso.Protect("tssecurity");

                // ===================== SECCIÓN: USUARIOS =====================
                var wsUsuario = wb.Worksheet("Usuario") ?? throw new InvalidOperationException("Hoja 'Usuario' no encontrada.");
                maxRows = listUsuario.Count + 500;
                wsUsuario.Range($"A2:{GetColumnLetter(columnasEsperadasUsuario.Length)}{maxRows}").Clear(XLClearOptions.Contents);

                for (int i = 0; i < listUsuario.Count; i++)
                {
                    var row = i + 2;
                    var usuario = listUsuario[i];
                    wsUsuario.Cell(row, 1).Value = usuario.Login;
                    wsUsuario.Cell(row, 2).Value = usuario.ApellidoPaterno;
                    wsUsuario.Cell(row, 3).Value = usuario.ApellidoMaterno;
                    wsUsuario.Cell(row, 4).Value = usuario.Nombres;
                    wsUsuario.Cell(row, 5).Value = usuario.Mail;
                    wsUsuario.Cell(row, 6).Value = usuario.Rol;
                    wsUsuario.Cell(row, 7).Value = usuario.Bloqueado;
                    wsUsuario.Cell(row, 8).Value = usuario.Resultado;
                    wsUsuario.Cell(row, 9).Value = usuario.Mensaje;
                    wsUsuario.Range(row, 1, row, columnasEsperadasUsuario.Length).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
                }

                // Hacer que las columnas relevantes sean responsivas
                wsUsuario.Column(1).AdjustToContents(); // Columna A - Login
                wsUsuario.Column(2).AdjustToContents(); // Columna B - Apellido Paterno
                wsUsuario.Column(3).AdjustToContents(); // Columna C - Apellido Materno
                wsUsuario.Column(4).AdjustToContents(); // Columna D - Nombres
                wsUsuario.Column(5).AdjustToContents(); // Columna E - Mail

                // Bloquear/desbloquear columnas - DESDE COLUMNA J (10) EN ADELANTE
                wsUsuario.Columns(1, 9).Style.Protection.Locked = false; // Desbloquear columnas A hasta I
                int lastColumnUsedUsuario = wsUsuario.LastColumnUsed().ColumnNumber();
                if (lastColumnUsedUsuario < 10) lastColumnUsedUsuario = 10; // Mínimo columna J
                wsUsuario.Columns(10, lastColumnUsedUsuario).Style.Protection.Locked = true; // Bloquear desde columna J en adelante

                // Bloquear la fila 1 encabezados
                wsUsuario.Row(1).Style.Protection.Locked = true;

                // Proteger la hoja con contraseña
                wsUsuario.Protect("tssecurity");

                // ===================== HOJA LISTAS =====================
                var listaHoja = wb.Worksheet("Listas") ?? throw new InvalidOperationException("Hoja 'Listas' no encontrada.");

                var listaOpcionesTipo = listTipoRecurso.Select(x => x.Nombre).ToList();
                var listaOpcionesRecursos = listRecurso.Select(r => $"{r.Codigo} - {r.Nombre}").Distinct().ToList();
                var listaOpcionesTipoAccion = listTipoAccion.Select(ta => ta.Nombre).ToList();
                var listaOpcionesRoles = listRol.Select(r => r.Nombre).ToList();

                listaHoja.Column(1).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listaOpcionesTipo.Count; i++)
                    listaHoja.Cell(i + 1, 1).Value = listaOpcionesTipo[i];

                listaHoja.Column(2).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listaOpcionesRecursos.Count; i++)
                    listaHoja.Cell(i + 1, 2).Value = listaOpcionesRecursos[i];

                listaHoja.Column(3).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listEstadoEliminar.Count; i++)
                    listaHoja.Cell(i + 1, 3).Value = listEstadoEliminar[i];

                listaHoja.Column(4).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listaOpcionesTipoAccion.Count; i++)
                    listaHoja.Cell(i + 1, 4).Value = listaOpcionesTipoAccion[i];

                listaHoja.Column(5).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listEstadoEliminar.Count; i++)
                    listaHoja.Cell(i + 1, 5).Value = listEstadoEliminar[i];

                listaHoja.Column(6).Clear(XLClearOptions.Contents);
                for (int i = 0; i < listaOpcionesRoles.Count; i++)
                    listaHoja.Cell(i + 1, 6).Value = listaOpcionesRoles[i];

                // Crear nombre definido para TipoRecurso
                if (listaOpcionesTipo.Count > 0)
                {
                    wb.DefinedNames.Add("TiposRecurso", listaHoja.Range($"A1:A{listaOpcionesTipo.Count}"));
                }

                // Crear nombre definido para TipoAccion
                if (listaOpcionesTipoAccion.Count > 0)
                {
                    wb.DefinedNames.Add("TiposAccion", listaHoja.Range($"D1:D{listaOpcionesTipoAccion.Count}"));
                }

                // Crear nombre definido para bloqueado (lista SI/NO en columna 5)
                if (listEstadoEliminar.Count > 0)
                {
                    wb.DefinedNames.Add("EstadoEliminar", listaHoja.Range($"C1:C{listEstadoEliminar.Count}"));
                    wb.DefinedNames.Add("EstadoBloqueado", listaHoja.Range($"E1:E{listEstadoEliminar.Count}"));
                }

                // Crear nombre definido para roles
                if (listaOpcionesRoles.Count > 0)
                {
                    wb.DefinedNames.Add("RolesUsuario", listaHoja.Range($"F1:F{listaOpcionesRoles.Count}"));
                }

                // ===================== VALIDACIONES =====================

                // Columna Tipo en Recurso (B)
                var rangoTipoRecurso = wsRecurso.Range($"B2:B{listRecurso.Count + 500}");
                var validacionTipoRecurso = rangoTipoRecurso.CreateDataValidation();
                validacionTipoRecurso.IgnoreBlanks = true;
                validacionTipoRecurso.InCellDropdown = true;
                validacionTipoRecurso.AllowedValues = XLAllowedValues.List;
                validacionTipoRecurso.List("=TiposRecurso");

                // Columna Eliminar en Recurso (G)
                var rangoEliminarRecurso = wsRecurso.Range($"G2:G{listRecurso.Count + 500}");
                var validacionEliminarRecurso = rangoEliminarRecurso.CreateDataValidation();
                validacionEliminarRecurso.IgnoreBlanks = true;
                validacionEliminarRecurso.InCellDropdown = true;
                validacionEliminarRecurso.AllowedValues = XLAllowedValues.List;
                validacionEliminarRecurso.List("=EstadoEliminar");

                // Validación TiposAccion en columna H
                var rangoTipoAccion = wsAccion.Range($"E2:E{listTipoAccion.Count + 500}");
                var validacionTipoAccion = rangoTipoAccion.CreateDataValidation();
                validacionTipoAccion.IgnoreBlanks = true;
                validacionTipoAccion.InCellDropdown = true;
                validacionTipoAccion.AllowedValues = XLAllowedValues.List;
                validacionTipoAccion.List("=TiposAccion");

                // Asignar validación de lista a celda A3 en hoja Permiso
                var validacionRolPermiso = wsPermiso.Cell("A3").CreateDataValidation();
                validacionRolPermiso.IgnoreBlanks = true;
                validacionRolPermiso.InCellDropdown = true;
                validacionRolPermiso.AllowedValues = XLAllowedValues.List;
                validacionRolPermiso.List("=RolesUsuario");

                // Asignar validación de lista a columna "Rol" en hoja Usuario
                var rangoRolUsuario = wsUsuario.Range($"F2:F{listUsuario.Count + 500}");
                var validacionRolUsuario = rangoRolUsuario.CreateDataValidation();
                validacionRolUsuario.IgnoreBlanks = true;
                validacionRolUsuario.InCellDropdown = true;
                validacionRolUsuario.AllowedValues = XLAllowedValues.List;
                validacionRolUsuario.List("=RolesUsuario");

                // Asignar validación de lista a columna "Bloqueado" en hoja Usuario
                var rangoBloqueadoUsuario = wsUsuario.Range($"G2:G{listUsuario.Count + 500}");
                var validacionBloqueadoUsuario = rangoBloqueadoUsuario.CreateDataValidation();
                validacionBloqueadoUsuario.IgnoreBlanks = true;
                validacionBloqueadoUsuario.InCellDropdown = true;
                validacionBloqueadoUsuario.AllowedValues = XLAllowedValues.List;
                validacionBloqueadoUsuario.List("=EstadoBloqueado");

                // ===================== FORMATO FINAL =====================
                wsRecurso.Columns().AdjustToContents();
                wsAccion.Columns().AdjustToContents();
                wsUsuario.Columns().AdjustToContents();
                //wsPermiso.Columns().AdjustToContents();
                // Ocultar hoja Listas
                listaHoja.Visibility = XLWorksheetVisibility.VeryHidden;

                //using var outputStream = new MemoryStream();

                ////wb.SaveAs(rutaSalida);
                //wb.SaveAs(outputStream);
                //string base64 = Convert.ToBase64String(outputStream.ToArray());
                //File.Delete(rutaPlantillaCopia);

                //return base64;

                wb.Save();
            }

            // Leer archivo modificado y convertir a base64
            byte[] archivoBytes = File.ReadAllBytes(rutaPlantillaCopia);
            File.Delete(rutaPlantillaCopia);

            string base64 = Convert.ToBase64String(archivoBytes);
            return base64;
        }



        private string GetColumnLetter(int columnNumber)
        {
            var dividend = columnNumber;
            var columnName = string.Empty;
            while (dividend > 0)
            {
                var modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }





        public string generarExcelSistema2(
            List<ExportarExcelRecursoDto> listRecurso,
            string[] cabeceraRecurso,
            List<ExportarExcelTipoRecursoDto> listTipoRecurso,
            List<ExportarExcelAccionDto> listAccion,
            string[] columnasEsperadasAccion,
            List<ExportarExcelTipoAccionDto> listTipoAccion,
            List<ExportarExcelUsuarioDto> listUsuario,
            string[] columnasEsperadasUsuario,
            List<ExportarExcelRolDto> listRol,
            List<ExportarExcelPermisoMatrizDto> listPermiso,
            string[] columnasEsperadasPermiso
        )
        {
            var listEstadoEliminar = new List<string> { "SI", "NO" };
            using var wb = new XLWorkbook();
            // 1. Aplicar estilo predeterminado al libro
            ApplyDefaultStyle(wb);
            // ===================== SECCIÓN: RECURSOS =====================
            var wsRecurso = wb.Worksheets.Add("Recurso");
            // Aplicar encabezado con estilo
            for (int i = 0; i < cabeceraRecurso.Length; i++)
            {
                var cell = wsRecurso.Cell(1, i + 1);
                cell.Value = cabeceraRecurso[i];
                cell.Style = GetStyleHeaders(XLAlignmentHorizontalValues.Left);
            }
            // Llenar datos de Recursos
            for (int i = 0; i < listRecurso.Count; i++)
            {
                var recurso = listRecurso[i];
                var row = i + 2;
                wsRecurso.Cell(row, 1).Value = recurso.Codigo;
                wsRecurso.Cell(row, 2).Value = recurso.Tipo;
                wsRecurso.Cell(row, 3).Value = recurso.Nombre;
                wsRecurso.Cell(row, 4).Value = recurso.Descripcion;
                wsRecurso.Cell(row, 5).Value = recurso.PerteneceA;
                wsRecurso.Cell(row, 6).Value = recurso.Orden;
                wsRecurso.Cell(row, 7).Value = recurso.Eliminar;
                var range = wsRecurso.Range(row, 1, row, cabeceraRecurso.Length);
                range.Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            }
            // ===================== SECCIÓN: ACCIONES =====================
            var wsAccion = wb.Worksheets.Add("Accion");
            // Aplicar encabezado con estilo
            for (int i = 0; i < columnasEsperadasAccion.Length; i++)
            {
                var cell = wsAccion.Cell(1, i + 1);
                cell.Value = columnasEsperadasAccion[i];
                cell.Style = GetStyleHeaders(XLAlignmentHorizontalValues.Left);
            }
            // Llenar datos de Acciones
            for (int i = 0; i < listAccion.Count; i++)
            {
                var accion = listAccion[i];
                var row = i + 2;
                wsAccion.Cell(row, 1).Value = accion.Recurso; // Recurso (dropdown)
                wsAccion.Cell(row, 2).Value = accion.Codigo;
                wsAccion.Cell(row, 3).Value = accion.Nombre;
                wsAccion.Cell(row, 4).Value = accion.Orden;
                wsAccion.Cell(row, 5).Value = accion.Eliminar;
                wsAccion.Cell(row, 6).Value = accion.Resultado;
                wsAccion.Cell(row, 7).Value = accion.Mensaje;
                wsAccion.Cell(row, 8).Value = accion.TipoAccion;
                var range = wsAccion.Range(row, 1, row, columnasEsperadasAccion.Length);
                range.Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            }

            // ===================== SECCIÓN: PERMISOS =====================
            var wsPermiso = wb.Worksheets.Add("Permisos");
            // Aplicar encabezado con estilo
            for (int i = 0; i < columnasEsperadasPermiso.Length; i++)
            {
                var cell = wsPermiso.Cell(1, i + 1);
                cell.Value = columnasEsperadasPermiso[i];
                cell.Style = GetStyleHeaders(XLAlignmentHorizontalValues.Left);

                // Aplicar rotación de texto solo a las columnas de roles (no a las fijas)
                // Suponiendo que las primeras columnas fijas son "Recurso - Acción", "Resultado", "Mensaje"
                // Las columnas de roles empiezan después de la primera columna
                if (i > 0 && !columnasEsperadasPermiso[i].Equals("Resultado", StringComparison.OrdinalIgnoreCase) &&
                    !columnasEsperadasPermiso[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.Alignment.SetTextRotation(90);
                }
            }
            // Llenar datos de Permisos
            for (int i = 0; i < listPermiso.Count; i++)
            {
                var permiso = listPermiso[i];
                var row = i + 2;
                wsPermiso.Cell(row, 1).Value = permiso.RecursoAccion;

                // Llenar los permisos por rol
                for (int j = 0; j < permiso.Roles.Count; j++)
                {
                    wsPermiso.Cell(row, j + 2).Value = permiso.Roles[j].TienePermiso;
                }

                var range = wsPermiso.Range(row, 1, row, columnasEsperadasPermiso.Length);
                range.Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            }

            // ===================== SECCIÓN: USUARIOS =====================
            var wsUsuario = wb.Worksheets.Add("Usuario");
            // Aplicar encabezado con estilo
            for (int i = 0; i < columnasEsperadasUsuario.Length; i++)
            {
                var cell = wsUsuario.Cell(1, i + 1);
                cell.Value = columnasEsperadasUsuario[i];
                cell.Style = GetStyleHeaders(XLAlignmentHorizontalValues.Left);
            }
            // Llenar datos de Usuarios
            for (int i = 0; i < listUsuario.Count; i++)
            {
                var usuario = listUsuario[i];
                var row = i + 2;
                wsUsuario.Cell(row, 1).Value = usuario.Login;
                wsUsuario.Cell(row, 2).Value = usuario.ApellidoPaterno;
                wsUsuario.Cell(row, 3).Value = usuario.ApellidoMaterno;
                wsUsuario.Cell(row, 4).Value = usuario.Nombres;
                wsUsuario.Cell(row, 5).Value = usuario.Mail;
                wsUsuario.Cell(row, 6).Value = usuario.Rol;
                wsUsuario.Cell(row, 7).Value = usuario.Bloqueado;
                wsUsuario.Cell(row, 8).Value = usuario.Resultado;
                wsUsuario.Cell(row, 9).Value = usuario.Mensaje;
                var range = wsUsuario.Range(row, 1, row, columnasEsperadasUsuario.Length);
                range.Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            }

            // ===================== HOJA OCULTA: LISTAS =====================
            var listaHoja = wb.Worksheets.Add("Listas");
            // Opciones para "Tipo" (Recurso)
            var listaOpcionesTipo = listTipoRecurso.Select(x => x.Nombre).ToList();
            // Opciones para "Pertenece A" y "Recurso" (ambos usan recurso)
            var listaOpcionesRecursos = listRecurso
                .Select(r => $"{r.Codigo} - {r.Nombre}")
                .Distinct()
                .ToList();
            // Opciones para "Tipo Acción"
            var listaOpcionesTipoAccion = listTipoAccion
                .Select(ta => ta.Nombre)
                .ToList();
            // Opciones para "Estado Eliminar" (ya está)
            // Opciones para "Bloqueado" (si aplica)
            var listaOpcionesBloqueado = new List<string> { "SI", "NO" };
            // Opciones para "Roles" (nueva sección)
            var listaOpcionesRoles = listRol.Select(r => r.Nombre).ToList();
            // Llenar hoja "Listas"
            // Columna A: Tipos de recurso
            for (int i = 0; i < listaOpcionesTipo.Count; i++)
                listaHoja.Cell(i + 1, 1).Value = listaOpcionesTipo[i];
            // Columna B: Recursos (para Pertenece A y Acción)
            for (int i = 0; i < listaOpcionesRecursos.Count; i++)
                listaHoja.Cell(i + 1, 2).Value = listaOpcionesRecursos[i];
            // Columna C: Estado Eliminar
            for (int i = 0; i < listEstadoEliminar.Count; i++)
                listaHoja.Cell(i + 1, 3).Value = listEstadoEliminar[i];
            // Columna D: Tipos de Acción
            for (int i = 0; i < listaOpcionesTipoAccion.Count; i++)
                listaHoja.Cell(i + 1, 4).Value = listaOpcionesTipoAccion[i];
            // Columna E: Bloqueado
            for (int i = 0; i < listaOpcionesBloqueado.Count; i++)
                listaHoja.Cell(i + 1, 5).Value = listaOpcionesBloqueado[i];
            // Columna F: Roles
            for (int i = 0; i < listaOpcionesRoles.Count; i++)
                listaHoja.Cell(i + 1, 6).Value = listaOpcionesRoles[i];
            // Aplicar estilo
            listaHoja.Range(1, 1, listaOpcionesTipo.Count, 1).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            listaHoja.Range(1, 2, listaOpcionesRecursos.Count, 2).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            listaHoja.Range(1, 3, listEstadoEliminar.Count, 3).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            listaHoja.Range(1, 4, listaOpcionesTipoAccion.Count, 4).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            listaHoja.Range(1, 5, listaOpcionesBloqueado.Count, 5).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);
            listaHoja.Range(1, 6, listaOpcionesRoles.Count, 6).Style = GetStyleBody(XLAlignmentHorizontalValues.Left);

            // ===================== RANGOS NOMBRADOS =====================
            // Validar y agregar rangos solo si las listas no están vacías
            if (listaOpcionesTipo.Count > 0)
                wb.DefinedNames.Add("TiposRecurso", listaHoja.Range($"A1:A{listaOpcionesTipo.Count}"));

            if (listaOpcionesRecursos.Count > 0)
                wb.DefinedNames.Add("RecursosSistema", listaHoja.Range($"B1:B{listaOpcionesRecursos.Count}"));

            if (listEstadoEliminar.Count > 0)
                wb.DefinedNames.Add("EstadoEliminar", listaHoja.Range($"C1:C{listEstadoEliminar.Count}"));

            if (listaOpcionesTipoAccion.Count > 0)
                wb.DefinedNames.Add("TiposAccion", listaHoja.Range($"D1:D{listaOpcionesTipoAccion.Count}"));

            if (listaOpcionesBloqueado.Count > 0)
                wb.DefinedNames.Add("EstadoBloqueado", listaHoja.Range($"E1:E{listaOpcionesBloqueado.Count}"));

            if (listaOpcionesRoles.Count > 0)
                wb.DefinedNames.Add("RolesUsuario", listaHoja.Range($"F1:F{listaOpcionesRoles.Count}"));

            // ===================== VALIDACIONES: RECURSO =====================
            var rangoTipo = wsRecurso.Range($"B2:B{listRecurso.Count + 500}");
            var validacionTipo = rangoTipo.CreateDataValidation();
            validacionTipo.IgnoreBlanks = true;
            validacionTipo.InCellDropdown = true;
            validacionTipo.AllowedValues = XLAllowedValues.List;
            validacionTipo.List("=TiposRecurso");
            var rangoPerteneceA = wsRecurso.Range($"E2:E{listRecurso.Count + 500}");
            var validacionPerteneceA = rangoPerteneceA.CreateDataValidation();
            validacionPerteneceA.IgnoreBlanks = true;
            validacionPerteneceA.InCellDropdown = true;
            validacionPerteneceA.AllowedValues = XLAllowedValues.List;
            validacionPerteneceA.List("=RecursosSistema");
            var rangoEliminarRecurso = wsRecurso.Range($"G2:G{listRecurso.Count + 500}");
            var validacionEliminarRecurso = rangoEliminarRecurso.CreateDataValidation();
            validacionEliminarRecurso.IgnoreBlanks = true;
            validacionEliminarRecurso.InCellDropdown = true;
            validacionEliminarRecurso.AllowedValues = XLAllowedValues.List;
            validacionEliminarRecurso.List("=EstadoEliminar");
            // ===================== VALIDACIONES: ACCION =====================
            var rangoRecursoAccion = wsAccion.Range($"A2:A{listAccion.Count + 500}");
            var validacionRecursoAccion = rangoRecursoAccion.CreateDataValidation();
            validacionRecursoAccion.IgnoreBlanks = true;
            validacionRecursoAccion.InCellDropdown = true;
            validacionRecursoAccion.AllowedValues = XLAllowedValues.List;
            validacionRecursoAccion.List("=RecursosSistema");
            var rangoEliminarAccion = wsAccion.Range($"E2:E{listAccion.Count + 500}");
            var validacionEliminarAccion = rangoEliminarAccion.CreateDataValidation();
            validacionEliminarAccion.IgnoreBlanks = true;
            validacionEliminarAccion.InCellDropdown = true;
            validacionEliminarAccion.AllowedValues = XLAllowedValues.List;
            validacionEliminarAccion.List("=EstadoEliminar");
            var rangoTipoAccion = wsAccion.Range($"H2:H{listAccion.Count + 500}");
            var validacionTipoAccion = rangoTipoAccion.CreateDataValidation();
            validacionTipoAccion.IgnoreBlanks = true;
            validacionTipoAccion.InCellDropdown = true;
            validacionTipoAccion.AllowedValues = XLAllowedValues.List;
            validacionTipoAccion.List("=TiposAccion");
            // ===================== VALIDACIONES: USUARIO =====================
            var rangoBloqueadoUsuario = wsUsuario.Range($"G2:G{listUsuario.Count + 500}");
            var validacionBloqueadoUsuario = rangoBloqueadoUsuario.CreateDataValidation();
            validacionBloqueadoUsuario.IgnoreBlanks = true;
            validacionBloqueadoUsuario.InCellDropdown = true;
            validacionBloqueadoUsuario.AllowedValues = XLAllowedValues.List;
            validacionBloqueadoUsuario.List("=EstadoBloqueado");
            // Validación para Rol en Usuario 
            var rangoRolUsuario = wsUsuario.Range($"F2:F{listUsuario.Count + 500}");
            var validacionRolUsuario = rangoRolUsuario.CreateDataValidation();
            validacionRolUsuario.IgnoreBlanks = true;
            validacionRolUsuario.InCellDropdown = true;
            validacionRolUsuario.AllowedValues = XLAllowedValues.List;
            validacionRolUsuario.List("=RolesUsuario");
            // ===================== FINALIZACIÓN =====================
            listaHoja.Visibility = XLWorksheetVisibility.VeryHidden;
            wsRecurso.Columns().AdjustToContents();
            wsAccion.Columns().AdjustToContents();
            wsUsuario.Columns().AdjustToContents();
            wsPermiso.Columns().AdjustToContents();

            //wb.SaveAs("ArchivoConCombo1.xlsm");
            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return Convert.ToBase64String(ms.ToArray());
        }




        public async Task<bool> GuardarArchivoAsync(string rutaArchivo, string nombreArchivo, IFormFile archivo)
        {
            try
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);
                Directory.CreateDirectory(folder);

                var rutaCompleta = Path.Combine(folder, nombreArchivo);

                using var stream = new FileStream(rutaCompleta, FileMode.Create);
                await archivo.CopyToAsync(stream);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<Dictionary<string, string>>> LeerHojaAsync(IFormFile archivo, string nombreHoja)
        {
            var resultado = new List<Dictionary<string, string>>();

            using var memoryStream = new MemoryStream();
            await archivo.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            using var workbook = new XLWorkbook(memoryStream);

            if (!workbook.TryGetWorksheet(nombreHoja, out var worksheet))
                throw new ArgumentException($"La hoja '{nombreHoja}' no existe en el archivo Excel.");

            var headerCells = worksheet.Row(1).Cells()
                        .Where(c => !c.WorksheetColumn().IsHidden) // Solo columnas visibles
                        .Where(c => !string.IsNullOrWhiteSpace(c.GetString())) // Solo con encabezado
                        .ToList();

            var headers = headerCells
                    .Select(c => c.GetString().Trim())
                    .ToList();

            // Validar que haya encabezados
            if (!headers.Any())
                throw new InvalidOperationException("La hoja no contiene encabezados.");

            // Guardamos los índices (número de columna) de los headers visibles
            var headerIndexes = headerCells.Select(c => c.Address.ColumnNumber).ToList();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                if (!row.Cells().Any(c => !string.IsNullOrWhiteSpace(c.GetString())))
                {
                    //continue;
                    break;
                }


                var fila = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < headers.Count; i++)
                {
                    int colIndex = headerIndexes[i];
                    var cell = row.Cell(colIndex);
                    var valor = cell?.GetString().Trim() ?? string.Empty;
                    fila[headers[i]] = valor;
                }

                resultado.Add(fila);
            }

            return resultado;
        }

        public async Task<List<PermisoExcelDto>> LeerHojaRolesAsync(IFormFile archivo, string nombreHoja)
        {
            var resultado = new List<PermisoExcelDto>();

            using var memoryStream = new MemoryStream();
            await archivo.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            using var workbook = new XLWorkbook(memoryStream);

            if (!workbook.TryGetWorksheet(nombreHoja, out var worksheet))
                throw new ArgumentException($"La hoja '{nombreHoja}' no existe.");

            // Encabezados: fila 5, solo columnas visibles y con texto
            var headerCells = worksheet.Row(4).Cells()
                .Where(c => !c.WorksheetColumn().IsHidden)
                .Where(c => !string.IsNullOrWhiteSpace(c.GetString()))
                .ToList();

            var headers = headerCells.Select(c => c.GetString().Trim()).ToList();
            var headerIndexes = headerCells.Select(c => c.Address.ColumnNumber).ToList();

            if (!headers.Any())
                throw new InvalidOperationException("No se encontraron encabezados en la fila 5.");

            // Leer filas de datos (empezando desde fila 5 en adelante)
            foreach (var row in worksheet.RowsUsed().Skip(2)) // Asumiendo que datos empiezan en fila 5
            {
                // Verificar si la fila tiene datos
                //if (!row.Cells().Any(c => !string.IsNullOrWhiteSpace(c.GetString())))
                //    continue;
                // Tomar valor de la primera columna (columna A = índice 1)
                var valorColumnaA = row.Cell(1).GetString().Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(valorColumnaA))
                {
                    break;
                }

                // La primera columna (columna A) tiene la acción
                var accionCell = row.Cell(1);
                var accion = accionCell?.GetString().Trim() ?? string.Empty;

                var dto = new PermisoExcelDto
                {
                    RecursoAccion = accion,
                    Permisos = new Dictionary<string, string>()
                };

                // Llenar permisos para cada rol (columna)
                for (int i = 0; i < headers.Count; i++)
                {
                    int colIndex = headerIndexes[i];
                    var cell = row.Cell(colIndex);
                    var valor = cell?.GetString().Trim() ?? string.Empty;
                    dto.Permisos[headers[i]] = valor; // Guarda "X" o vacío
                }

                resultado.Add(dto);
            }

            return resultado;
        }

        public string ReportGeneric<T>(string[] headers, List<T> items)
        {
            string docBase64 = "";

            //Obtenemos las propiedades de la lista T
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            using (XLWorkbook libro = new())
            {
                using MemoryStream ms = new();

                int filaInicial = 1;
                int cabsTotal = headers.Length;

                var worksheets = libro.Worksheets.Add("Hoja1");
                worksheets.Columns(1, cabsTotal).Width = 20;

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheets.Cell(filaInicial, i + 1).Value = headers[i];
                }
                worksheets.Range(filaInicial, 1, filaInicial, cabsTotal).Style = GetStyleHeaders();

                foreach (T item in items)
                {
                    //Datos
                    filaInicial++;

                    for (int i = 0; i < props.Length; i++)
                    {
                        worksheets.Cell(filaInicial, i + 1).Value = props[i].GetValue(item, null)?.ToString();
                    }
                }
                worksheets.Range(4, 1, filaInicial, cabsTotal).Style.Font.FontSize = 10;
                libro.SaveAs(ms);
                docBase64 = Convert.ToBase64String(ms.ToArray());
            }

            return docBase64;
        }

        public string ReportGenericRoles<T>(string[] headers, List<T> items)
        {
            string docBase64 = "";

            using var libro = new XLWorkbook();
            using var ms = new MemoryStream();

            var worksheet = libro.Worksheets.Add("Hoja1");
            int filaInicial = 1;

            // Configurar ancho de columnas
            worksheet.Column(1).Width = 50; // Primera columna más ancha
            for (int i = 2; i <= headers.Length; i++)
            {
                worksheet.Column(i).Width = 3; // Resto de columnas
            }

            // Ajustar ancho de columnas Resultado y Mensaje
            for (int i = 0; i < headers.Length; i++)
            {
                if (headers[i].Equals("Resultado", StringComparison.OrdinalIgnoreCase) ||
                    headers[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(i + 1).Width = 40;
                }
                if (headers[i].Equals("Resultado", StringComparison.OrdinalIgnoreCase) ||
                    headers[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(i + 1).Width = 40;
                }

                if (headers[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(i + 1).Style.Alignment.WrapText = true;
                }
            }

            // Encabezados
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(filaInicial, i + 1).Value = headers[i];
            }

            // Estilo de encabezados
            worksheet.Range(filaInicial, 1, filaInicial, headers.Length).Style = GetStyleHeaders();
            worksheet.Range(filaInicial, 1, filaInicial, headers.Length)
                     .Style.Alignment.SetTextRotation(90);

            // Aplicar rotación horizontal (0°) solo a columnas Resultado y Mensaje
            for (int i = 0; i < headers.Length; i++)
            {
                if (headers[i].Equals("Objeto - Acción", StringComparison.OrdinalIgnoreCase) ||
                    headers[i].Equals("Resultado", StringComparison.OrdinalIgnoreCase) ||
                    headers[i].Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Cell(filaInicial, i + 1).Style.Alignment.SetTextRotation(0);
                }
            }

            // Datos
            foreach (var item in items)
            {
                filaInicial++;

                if (item is PermisoExcelDto dto)
                {
                    worksheet.Cell(filaInicial, 1).Value = dto.RecursoAccion;

                    for (int i = 1; i < headers.Length; i++)
                    {
                        var header = headers[i];
                        if (header.Equals("Resultado", StringComparison.OrdinalIgnoreCase))
                        {
                            worksheet.Cell(filaInicial, i + 1).Value = dto.Resultado;
                        }
                        else if (header.Equals("Mensaje", StringComparison.OrdinalIgnoreCase))
                        {
                            worksheet.Cell(filaInicial, i + 1).Value = dto.Mensaje;
                        }
                        else if (dto.Permisos != null && dto.Permisos.TryGetValue(header, out var valor))
                        {
                            worksheet.Cell(filaInicial, i + 1).Value = valor;
                        }
                    }
                }
                else
                {
                    var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    for (int i = 0; i < props.Length; i++)
                    {
                        var value = props[i].GetValue(item, null)?.ToString();
                        worksheet.Cell(filaInicial, i + 1).Value = value;
                    }
                }
            }

            // Estilo de datos (ajustar para fila inicial en 2)
            worksheet.Range(2, 1, filaInicial, headers.Length).Style.Font.FontSize = 10;
            worksheet.Range(2, 1, filaInicial, headers.Length).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            // Ajustar altura automática
            worksheet.Rows().AdjustToContents();

            // Guardar
            libro.SaveAs(ms);
            docBase64 = Convert.ToBase64String(ms.ToArray());

            return docBase64;
        }



        private static void ApplyDefaultStyle(XLWorkbook wb)
        {
            wb.Style.Font.FontName = "Arial";
            wb.Style.Font.FontSize = 8;
            wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }

        private static IXLStyle GetStyleTitle()
        {
            var style = XLWorkbook.DefaultStyle;
            style.Font.FontColor = XLColor.Black;
            style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            style.Font.Bold = true;
            style.Font.FontSize = 13.5;

            return style;

        }

        private static IXLStyle GetStyleHeaders(XLAlignmentHorizontalValues alignment = XLAlignmentHorizontalValues.Left)
        {
            var style = XLWorkbook.DefaultStyle;
            style.Font.FontColor = XLColor.White;
            style.Fill.SetBackgroundColor(XLColor.FromArgb(128, 128, 128));
            style.Font.FontSize = 8;
            style.Font.FontName = "Arial";
            style.Font.Bold = true;
            style.Alignment.Horizontal = alignment;

            return style;
        }

        private static IXLStyle GetStyleBody(XLAlignmentHorizontalValues alignment = XLAlignmentHorizontalValues.Left)
        {
            var style = XLWorkbook.DefaultStyle;
            style.Font.FontSize = 8;
            style.Font.FontName = "Arial";
            style.Alignment.Horizontal = alignment;

            return style;
        }


    }
}