namespace TsSecurity.Application.DTOs.Aplicacion
{
    public class AplicacionUpdateRequestDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}
