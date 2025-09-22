using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class TemplateService : ITemplateService
    {
        public async Task<string> RenderTemplateAsync(string path, List<TemplatePlaceholderDto> placeholders)
        {
            if (!File.Exists(path)) return string.Empty;

            var content = await File.ReadAllTextAsync(path);

            foreach (var item in placeholders)
            {
                content = content.Replace(item.Marcador, item.Valor);
            }

            return content;
        }
    }
}
