using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class RestriccionAcceso : BaseAuditableEntity
    {
        public int UsuarioId { get; set; }
        public int TipoMotivoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public Usuario Usuario { get; set; }
    }
}
