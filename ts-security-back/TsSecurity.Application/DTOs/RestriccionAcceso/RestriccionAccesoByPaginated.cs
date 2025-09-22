namespace TsSecurity.Application.DTOs.RestriccionAcceso
{
    public class RestriccionAccesoByPaginated
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string Motivo { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}