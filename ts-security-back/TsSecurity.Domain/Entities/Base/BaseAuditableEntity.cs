namespace TsSecurity.Domain.Entities.Base
{
    public abstract class BaseAuditableEntity : BaseEntity
    {
        public DateTime FechaCreacion { get; set; }

        public string UsuarioCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }

        public string? UsuarioModificacion { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
