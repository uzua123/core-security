namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Aplicacion { get; set; }
        public string RecursoPadre { get; set; }
        public int Orden { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}