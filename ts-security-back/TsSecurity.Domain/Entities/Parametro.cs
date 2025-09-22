using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Parametro : BaseAuditableEntity 
    {
        public string? CodigoParametro { get; set; }
        public string NombreParametro { get; set; }
        public string? DescripcionParametro { get; set; }
        public string? ValorParametro { get; set; }
        public int? ValorEnteroParametro { get; set; }
        public int OrdenParametro { get; set; }
        public bool PorDefectoParametro { get; set; }
        public string? CodigoPadreParametro { get; set; }
    }
}