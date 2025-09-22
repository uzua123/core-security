namespace TsSecurity.Application.DTOs.Dashboard
{
    public class UsuariosActivosAnualDto
    {
        public int Anio { get; set; }
        public List<UsuariosActivosMesDto> Meses { get; set; }
    }

    public class UsuariosActivosMesDto
    {
        public string Mes { get; set; }
        public int Total { get; set; }
    }
}
