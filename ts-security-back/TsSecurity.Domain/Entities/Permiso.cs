namespace TsSecurity.Domain.Entities
{
    public class Permiso
    {
        public int AccionId { get; set; }
        public int RolId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }

        public Accion Accion { get; set; }
        public Rol Rol { get; set; }

    }
}
