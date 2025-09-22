namespace TsSecurity.Application.DTOs.Accion
{
    public class AccionUpdateRequestDto
    {
        public int Id { get; set; }
        public int RecursoId { get; set; }
        public int TipoAccion { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
