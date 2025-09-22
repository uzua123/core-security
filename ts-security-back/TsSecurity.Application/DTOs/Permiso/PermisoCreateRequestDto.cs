namespace TsSecurity.Application.DTOs.Permiso
{
    public class PermisoCreateRequestDto
    {
        public int AccionId { get; set; }
        public List<int> Roles { get; set; } = new();
    }
}
