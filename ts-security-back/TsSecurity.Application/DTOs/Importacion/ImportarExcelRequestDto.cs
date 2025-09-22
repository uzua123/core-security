using Microsoft.AspNetCore.Http;

namespace TsSecurity.Application.DTOs.Importacion
{
    public class ImportarExcelRequestDto
    {
        public int EmpresaId { get; set; }
        public int AplicacionId { get; set; }
        public IFormFile Archivo { get; set; } = null!;
    }
}
