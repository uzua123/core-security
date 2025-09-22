namespace TsSecurity.Application.DTOs.UsuarioRol
{
    public class UsuarioRolUpdateRequestDto
    {
        public int Id { get; set; }
        public int RolId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }
}
