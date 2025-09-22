using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsSecurity.Application.DTOs.Aplicacion
{
    public class AplicacionCreateRequestDto
    {
        public int EmpresaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}
