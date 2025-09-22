using TsSecurity.Application.DTOs.Common;

namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface ITemplateService
    {
        Task<string> RenderTemplateAsync(string path, List<TemplatePlaceholderDto> placeholders);

    }
}
