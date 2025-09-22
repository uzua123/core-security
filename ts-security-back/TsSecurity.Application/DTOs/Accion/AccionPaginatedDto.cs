namespace TsSecurity.Application.DTOs.Accion
{
    public class AccionPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string TipoAccion { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}
