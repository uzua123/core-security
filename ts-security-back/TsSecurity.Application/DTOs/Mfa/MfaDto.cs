namespace TsSecurity.Application.DTOs.Mfa
{
    public class MfaConfiguraResponseDto
    {
        public string Cuenta { get; set; } = string.Empty;
        public string ClaveManual { get; set; } = string.Empty;
        public string QrBase64 { get; set; } = string.Empty;
    }

    public class MfaHabilitarRequestDto
    {
        public string Codigo { get; set; } = string.Empty;
    }

    public class MfaDeshabilitarRequestDto
    {
        public string Codigo { get; set; } = string.Empty;
    }

    public class MfaValidarRequestDto
    {
        public string Codigo { get; set; } = string.Empty;
    }

    public class MfaHabilitarResponseDto
    {
        public IEnumerable<string>? RecoveryCodes { get; set; }
    }

}
