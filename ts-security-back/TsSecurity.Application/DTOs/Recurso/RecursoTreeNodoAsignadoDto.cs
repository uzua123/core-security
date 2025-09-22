namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoTreeNodoAsignadoDto
    {
        public int Id { get; init; }
        public int? MenuPadreId { get; init; }
        public int Orden { get; init; }
    }
}