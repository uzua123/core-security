namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoMenuByRolDto
    {
        public int RecursoId { get; set; }
        public int? RecursoPadreId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? EnlaceEnrutador { get; set; }
        public int Orden { get; set; }
    }
}
