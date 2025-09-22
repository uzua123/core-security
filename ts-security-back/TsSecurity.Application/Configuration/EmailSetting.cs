namespace TsSecurity.Application.Configuration
{
    public class EmailSetting
    {
        public string FromName { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; } = string.Empty;
        public string SmtpPass { get; set; } = string.Empty;

        public TemplatesSetting Templates { get; set; }
    }

    public class TemplatesSetting
    {
        public BienvenidaSetting Bienvenida { get; set; }
        public RecuperarContraseniaSetting RecuperarContrasenia { get; set; }
    }

    public class BienvenidaSetting
    {
        public string Subject { get; set; }
        public string HtmlTemplatePath { get; set; }
        public string ResetPasswordUrl { get; set; }
    }

    public class RecuperarContraseniaSetting
    {
        public string Subject { get; set; }
        public string HtmlTemplatePath { get; set; }
    }
}
