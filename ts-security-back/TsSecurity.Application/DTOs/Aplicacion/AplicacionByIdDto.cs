namespace TsSecurity.Application.DTOs.Aplicacion
{
    public class AplicacionByIdDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Version { get; set; }

        public int Estado { get; set; }
    }
}
