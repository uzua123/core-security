namespace TsSecurity.Application.DTOs.Empresa
{
    public class EmpresaPaginatedDto 
    {
        public int NumeroFila { get; set; }
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public int Estado { get; set; }
        public string NombreEstado { get; set; }
    }
}
