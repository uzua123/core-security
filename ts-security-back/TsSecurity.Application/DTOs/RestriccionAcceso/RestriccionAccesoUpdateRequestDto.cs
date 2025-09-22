namespace TsSecurity.Application.DTOs.RestriccionAcceso
{
    public class RestriccionAccesoUpdateRequestDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int TipoMotivoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
