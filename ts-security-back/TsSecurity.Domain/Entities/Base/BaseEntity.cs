namespace TsSecurity.Domain.Entities.Base
{
    public abstract class BaseEntity 
    {
        public int Id { get; set; }
        public byte Estado { get; set; }
        public bool EsEliminado { get; set; }
    }
}