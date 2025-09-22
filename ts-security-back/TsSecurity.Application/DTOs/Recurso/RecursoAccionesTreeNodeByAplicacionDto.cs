namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoAccionesTreeNodeByAplicacionDto
    {
        public int Id { get; init; }
        public string Nombre { get; set; }
        public int? RecursoPadreId { get; init; }
        public int Orden { get; init; }
        public string Icono { get; set; }
        public List<RecursoTreeNodeAccionByAplicacionDto>? Acciones { get; set; }
    }

    public class RecursoTreeNodeAccionByAplicacionDto
    {
        public int Id { get; init; }
        public string Nombre { get; set; }
    }
}
