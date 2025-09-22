namespace TsSecurity.Domain.Entities
{
    public class RecuperacionContrasenia
    {

        //public Guid Id { get; set; } = Guid.NewGuid();

        public int Id { get; set; }
        public int UsuarioId { get; set; }

        public string Token { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public DateTime FechaExpiracion { get; set; }

        public bool EsUsado { get; set; } = false;
        public DateTime? FechaUso { get; set; }



        public Usuario Usuario { get; set; } 
    }
}
