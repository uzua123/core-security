using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Empresa : BaseAuditableEntity
    {
        public string Codigo { get; set; }
        public string RazonSocial { get; set; }

        


        public ICollection<Aplicacion> Aplicaciones { get; set; }
        public ICollection<Rol> Roles { get; set; }
        public ICollection<Usuario> Usuarios { get; set; }
    }
}