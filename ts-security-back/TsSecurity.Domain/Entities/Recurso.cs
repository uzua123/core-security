using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Recurso : BaseAuditableEntity
    {
        public int AplicacionId { get; set; }
        public int? RecursoPadreId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public int TipoRecurso { get; set; }
        public string? EnlaceEnrutador { get; set; }
        public int Orden { get; set; }




        public Recurso? RecursoPadre { get; set; }
        public Aplicacion Aplicacion { get; set; }
        public ICollection<Accion> Acciones { get; set; }
    }
}