namespace TsSecurity.Application.DTOs.UsuarioRol
{
    public class UsuarioRolByIdDto
    {
        public int Id { get; set; }
        public int IdEmpresa { get; set; }
        public int IdAplicacion { get; set; }
        public int IdRol { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }
}
