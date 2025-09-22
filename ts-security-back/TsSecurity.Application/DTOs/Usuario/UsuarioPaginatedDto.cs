namespace TsSecurity.Application.DTOs.Usuario
{
    public class UsuarioPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Empresa { get; set; }
        public string Correo { get; set; }
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }
        public string TipoMFA { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}
