namespace TsSecurity.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresInMinutes { get; set; }
        public AuthUsuarioResponseDto Usuario { get; set; } = new();
        //public List<RoleDto> Roles { get; set; }
    }

    public class AuthUsuarioResponseDto
    {
        public int Id { get; set; }
        public int RolId { get; set; }
        public string NombreRol { get; set; }
        public string Login { get; set; }
        public string NombreCompleto { get; set; }
        public int EmpresaId { get; set; }
        public string NombreEmpresa { get; set; }
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }


    }

    public class RoleDto
    {
        public int RolId { get; set; }
        public string Codigo { get; set; }
        public string NombreRol { get; set; }
    }
}
