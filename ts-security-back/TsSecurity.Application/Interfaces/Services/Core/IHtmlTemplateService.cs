using TsSecurity.Application.DTOs.Common;

namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IHtmlTemplateService
    {
        Task<(string subject, string html)> BienvenidaAsync(List<TemplatePlaceholderDto> campos);
        Task<(string subject, string html)> RecuperarContraseniaAsync(List<TemplatePlaceholderDto> campos);
    }
}
