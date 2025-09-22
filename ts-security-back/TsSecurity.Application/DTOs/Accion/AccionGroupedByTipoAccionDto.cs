namespace TsSecurity.Application.DTOs.Accion
{
    public class AccionGroupedByTipoAccionDto
    {
        public int TipoAccionId { get; set; }
        public string NombreTipoAccion { get; set; }
        public List<AccionItemDto> Acciones { get; set; }
    }
    public class AccionItemDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
