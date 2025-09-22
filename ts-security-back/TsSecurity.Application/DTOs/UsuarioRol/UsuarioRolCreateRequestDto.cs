namespace TsSecurity.Application.DTOs.UsuarioRol
{
    public class UsuarioRolCreateRequestDto
    {
        public int RolId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }
}
