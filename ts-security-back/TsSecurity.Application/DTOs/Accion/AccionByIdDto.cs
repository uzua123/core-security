namespace TsSecurity.Application.DTOs.Accion
{
    public class AccionByIdDto
    {
        public int Id { get; set; }
        public int TipoAccion { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Orden { get; set; }
        public int Estado { get; set; }
    }
}
