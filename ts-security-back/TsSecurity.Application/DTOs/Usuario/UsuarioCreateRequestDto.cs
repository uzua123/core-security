namespace TsSecurity.Application.DTOs.Usuario
{
    public class UsuarioCreateRequestDto
    {
        public int EmpresaId { get; set; }
        public int TipoDocumento { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }
        public byte TipoMFA { get; set; }
        public bool Estado { get; set; }
    }
}
