namespace TsSecurity.Application.DTOs.Rol
{
    public class RolUpdateRequestDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public bool Estado { get; set; }
    }
}
