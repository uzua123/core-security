namespace TsSecurity.Application.DTOs.Exportar
{
    public class ExcelDatoGeneralDto
    {
        public string Empresa { get; set; }
        public string Aplicacion { get; set; }
        public string Version { get; set; }
    }

    public class ExportarExcelDto
    {
        public string NombreArchivo { get; set; }
        public string Base64 { get; set; }
    }

    public class ExportarExcelTipoRecursoDto
    {
        public string Nombre { get; set; }
    }


    public class ExportarExcelRecursoDto
    {
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string PerteneceA { get; set; }
        public string Orden { get; set; }
        public string Eliminar { get; set; }
        public string Resultado { get; set; }
        public string Mensaje { get; set; }
    }

    public class ExportarExcelTipoAccionDto
    {
        public string Nombre { get; set; }
    }

    public class ExportarExcelAccionDto
    {
        public string Recurso { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Orden { get; set; }
        //public string Auditable { get; set; }
        public string Eliminar { get; set; }
        public string Resultado { get; set; }
        public string Mensaje { get; set; }
        public string TipoAccion { get; set; }
    }

    public class ExportarExcelRolDto
    {
        public string Nombre { get; set; }
    }

    public class ExportarExcelUsuarioDto
    {
        public string Login { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Nombres { get; set; }
        public string Mail { get; set; }
        public string Rol { get; set; }
        public string Bloqueado { get; set; }
        public string Resultado { get; set; }
        public string Mensaje { get; set; }
    }




    public class ExportarExcelPermisoMatrizDto
    {
        public string RecursoAccion { get; set; }
        public List<ExportarExcelRolPermisoDto> Roles { get; set; } = new();
    }

    public class ExportarExcelRolPermisoDto
    {
        public string RolNombre { get; set; }
        public string TienePermiso { get; set; }
    }

}
