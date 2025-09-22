using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Rol : BaseAuditableEntity
    {
        public int EmpresaId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }



        public Empresa Empresa { get; set; }
        public ICollection<Permiso> Permisos { get; set; }



        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
    }
}