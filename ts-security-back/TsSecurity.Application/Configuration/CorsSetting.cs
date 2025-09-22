namespace TsSecurity.Application.Configuration
{
    public class CorsSetting
    {
        public string Name { get; set; } = string.Empty;

        public List<string> Urls { get; set; } = new();
    }
}
