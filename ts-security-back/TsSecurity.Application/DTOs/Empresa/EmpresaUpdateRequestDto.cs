namespace TsSecurity.Application.DTOs.Empresa
{
    public class EmpresaUpdateRequestDto
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public bool Estado { get; set; }
    }
}
