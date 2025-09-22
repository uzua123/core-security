namespace TsSecurity.Application.DTOs.Rol
{
    public class RolPaginatedDto
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Aplicacion { get; set; }
        public string Empresa { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}