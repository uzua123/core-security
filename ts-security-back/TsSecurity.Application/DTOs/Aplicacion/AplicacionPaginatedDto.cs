namespace TsSecurity.Application.DTOs.Aplicacion
{
    public class AplicacionPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}
