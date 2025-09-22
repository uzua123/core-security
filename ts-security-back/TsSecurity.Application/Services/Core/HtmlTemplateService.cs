using Microsoft.Extensions.Options;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class HtmlTemplateService : IHtmlTemplateService
    {
        private readonly EmailSetting _emailSetting;
        private readonly ITemplateService _templateService;


        public HtmlTemplateService(IOptionsMonitor<EmailSetting> emailSetting, ITemplateService templateService)
        {
            _emailSetting = emailSetting.CurrentValue;
            _templateService = templateService;
        }

        public async Task<(string subject, string html)> BienvenidaAsync(List<TemplatePlaceholderDto> placeholders)
        {
            var url = new TemplatePlaceholderDto() { Marcador = "[URL]", Valor = _emailSetting.Templates.Bienvenida.ResetPasswordUrl };
            placeholders.Add(url);
            var path = Path.Combine(Environment.CurrentDirectory, _emailSetting.Templates.Bienvenida.HtmlTemplatePath);
            var html = await _templateService.RenderTemplateAsync(path, placeholders);
            return (_emailSetting.Templates.Bienvenida.Subject, html);
        }

        public async Task<(string subject, string html)> RecuperarContraseniaAsync(List<TemplatePlaceholderDto> placeholders)
        {
            var path = Path.Combine(Environment.CurrentDirectory, _emailSetting.Templates.RecuperarContrasenia.HtmlTemplatePath);
            var html = await _templateService.RenderTemplateAsync(path, placeholders);
            return (_emailSetting.Templates.RecuperarContrasenia.Subject, html);
        }
    }
}