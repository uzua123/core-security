namespace TsSecurity.Application.DTOs.Security
{
    public class SecurityMenuItemDto
    {
        public string Label { get; set; }
        public string Icon { get; set; }
        public string To { get; set; }
        //public string Url { get; set; }
        //public string Target { get; set; }
        //public string Badge { get; set; }
        //public string Class { get; set; }
        //public bool? PreventExact { get; set; }
        public List<SecurityMenuItemDto>? Items { get; set; }
        public List<string> Actions { get; set; }
    }
}
