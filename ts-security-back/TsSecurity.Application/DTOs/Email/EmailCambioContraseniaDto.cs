namespace TsSecurity.Application.DTOs.Email
{
    public class EmailCambioContraseniaDto
    {
        public string NombreUsuario { get; set; }
        public string CorreoUsuario { get; set; }
        public string CodigoReseteoContrasenia { get; set; }
    }
}