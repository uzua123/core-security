namespace TsSecurity.Application.DTOs.Usuario
{
    public class UsuarioByIdDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public int TipoDocumento { get; set; }
        public string Login { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string NumeroDocumento { get; set; }
        public string Correo { get; set; }
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }
        public byte TipoMFA { get; set; }
        public int Estado { get; set; }
    }
}
