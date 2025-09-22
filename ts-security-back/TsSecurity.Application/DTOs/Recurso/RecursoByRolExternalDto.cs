namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoByRolExternalDto
    {
        public int RecursoId { get; set; }
        public int? RecursoPadreId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? EnlaceEnrutador { get; set; }
        public string Icono { get; set; }
        public int Orden { get; set; }
        public string CodigoTipoRecurso { get; set; }
        public string NombreTipoRecurso { get; set; }
    }
}
