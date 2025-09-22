namespace TsSecurity.Application.DTOs.Security
{
    public class LoginDto
    {
        public int Id { get; set; }
        public int RolId { get; set; }
        public string NombreRol { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }
        public int EmpresaId { get; set; }
        public string NombreEmpresa { get; set; }
        public string Token { get; set; }
        public DateTime Expira { get; set; }

    }
}
