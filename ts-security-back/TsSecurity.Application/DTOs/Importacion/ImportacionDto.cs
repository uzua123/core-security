namespace TsSecurity.Application.DTOs.Importacion
{
    public class ImportacionExcelDto
    {
        public string NombreArchivo { get; set; }
        public List<ResumenImportacionExcelHoja> Hojas { get; set; }
    }

    public class ResumenImportacionExcelHoja
    {
        public string NombreHoja { get; set; }
        public string Base64 { get; set; }
        public int TotalRegistro { get; set; }
        public int TotalCorrectos { get; set; }
        public int TotalConErrores { get; set; }
        public string Etapa { get; set; }
    }

    public class RecursoExcelDto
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

    public class AccionExcelDto
    {
        public string Recurso { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Orden { get; set; }
        public string TipoAccion { get; set; }
        public string Eliminar { get; set; }
        public string Resultado { get; set; }
        public string Mensaje { get; set; }
    }

    //public class PermisoExcelDto
    //{
    //    public string Accion { get; set; }
    //    public string Resultado { get; set; }
    //    public string Mensaje { get; set; }
    //}
    public class PermisoExcelDto
    {
        public string RecursoAccion { get; set; }
        public Dictionary<string, string> Permisos { get; set; } = new();
        public string Resultado { get; set; }
        public string Mensaje { get; set; }
    }


    public class UsuarioExcelDto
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

}
