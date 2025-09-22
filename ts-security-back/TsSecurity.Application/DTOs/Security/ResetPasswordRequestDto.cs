namespace TsSecurity.Application.DTOs.Security
{
    public class ResetPasswordRequestDto
    {
        public string CorreoUsuario { get; set; } = string.Empty;
        public string CodigoReseteoContrasenia { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
    }
}
