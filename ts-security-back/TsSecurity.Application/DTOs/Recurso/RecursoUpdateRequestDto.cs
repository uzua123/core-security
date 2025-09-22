namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoUpdateRequestDto
    {
        public int Id { get; set; }
        public int AplicacionId { get; set; }
        public int? RecursoPadreId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int TipoRecurso { get; set; }
        public string? EnlaceEnrutador { get; set; }
        public string? Icono { get; set; }
        public bool Estado { get; set; }
    }
}
