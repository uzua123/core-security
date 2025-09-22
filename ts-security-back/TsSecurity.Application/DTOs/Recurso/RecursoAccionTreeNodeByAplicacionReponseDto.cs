namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoAccionTreeNodeByAplicacionReponseDto
    {
        public string Key { get; set; }
        public string Label { get; set; }
        public RecursoAccionTreeNodeResponseDto Data { get; set; } = new RecursoAccionTreeNodeResponseDto();
        public string Icon { get; set; }
        public List<RecursoAccionTreeNodeByAplicacionReponseDto> Children { get; set; } = new List<RecursoAccionTreeNodeByAplicacionReponseDto>();
    }

    public class RecursoAccionTreeNodeResponseDto
    {
        public int AccionId { get; set; }
        public int RecursoId { get; set; }
    }
}
