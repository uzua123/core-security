namespace TsSecurity.Application.DTOs.Rol
{
    public class RolByIdDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public byte Estado { get; set; }
    }
}