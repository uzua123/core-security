namespace TsSecurity.Application.DTOs.HistorialAcceso
{
    public class HistorialAccesoCreateRequest
    {
        public int UsuarioId { get; set; }
        public int AplicacionId { get; set; }
        public int EmpresaId { get; set; }
        public int TipoAcceso { get; set; }
        public bool Exitoso { get; set; }
        public string DireccionIp { get; set; }
        public string Detalle { get; set; }
    }
}
