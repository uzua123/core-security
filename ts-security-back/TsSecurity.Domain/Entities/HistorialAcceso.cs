namespace TsSecurity.Domain.Entities
{
    public class HistorialAcceso
    {
        public int Id { get; set; }
        public DateTime FechaAcceso { get; set; }
        public string LoginUsuario { get; set; }
        public int TipoAcceso { get; set; }
        public bool Exitoso { get; set; }
        public int? UsuarioId { get; set; }
        public int? AplicacionId { get; set; }
        public int? EmpresaId { get; set; }
        public string DireccionIp { get; set; }
        public string Detalle { get; set; }

        public Usuario Usuario { get; set; }
        public Aplicacion Aplicacion { get; set; }
        public Empresa Empresa { get; set; }
    }
}
