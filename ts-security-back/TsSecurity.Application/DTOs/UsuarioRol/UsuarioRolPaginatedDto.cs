namespace TsSecurity.Application.DTOs.UsuarioRol
{
    public class UsuarioRolPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public int IdRol { get; set; }
        public string Rol { get; set; }
        public string Empresa { get; set; }
        public string FechaAsignacion { get; set; }
        public string FechaInicio { get; set; }
        public string FechaExpiracion { get; set; }
    }
}
