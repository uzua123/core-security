using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Accion : BaseAuditableEntity
    {
        public int RecursoId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Orden { get; set; }
        public int TipoAccion { get; set; }

        public Recurso Recurso { get; set; }

        public ICollection<Permiso> Permisos { get; set; }

    }
}
