namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoByAplicacionDto
    {
        public int Id { get; init; }
        public string NombreMenu { get; set; }
        public int? MenuPadreId { get; init; }
        public int Orden { get; init; }
        // Aqui vendran los ids de acciones
        public List<RecursoByAplicacionAccionDto>? Acciones { get; set; }
    }

    public class RecursoByAplicacionAccionDto
    {
        public int Id { get; init; }
        public string NombreAccion { get; set; }
    }
}