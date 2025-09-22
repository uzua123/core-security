namespace TsSecurity.Domain.Entities
{
    public class PlataformaToken 
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Token { get; set; }
        public int VidaToken { get; set; }
        public byte Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }


        public Usuario Usuario { get; set; }
    }
}
