namespace TsSecurity.Application.DTOs.Accion
{
    public class AccionCreateRequestDto
    {
        public int RecursoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int TipoAccion { get; set; }
    }
}
