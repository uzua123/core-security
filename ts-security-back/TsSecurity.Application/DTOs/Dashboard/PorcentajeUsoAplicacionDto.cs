namespace TsSecurity.Application.DTOs.Dashboard
{
    public class PorcentajeUsoAplicacionDto
    {
        public string NombreAplicacion { get; set; }
        public string Descripcion { get; set; }
        public int Porcentaje { get; set; }
        public int TotalUsuarios { get; set; }
    }

}
