using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Aplicacion : BaseAuditableEntity 
    {
        public string Codigo { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string Version { get; set; }



        public Empresa Empresa { get; set; }
        public ICollection<Recurso> Recursos { get; set; }
    }
}