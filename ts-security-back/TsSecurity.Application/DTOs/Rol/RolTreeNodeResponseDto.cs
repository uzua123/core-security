namespace TsSecurity.Application.DTOs.Rol
{
    public class RolTreeNodeResponseDto
    {
        public string Key { get; set; }
        public string Label { get; set; }
        public string Data { get; set; }
        public string Icon { get; set; }
        public List<RolTreeNodeResponseDto> Children { get; set; } = new List<RolTreeNodeResponseDto>();
    }
}
