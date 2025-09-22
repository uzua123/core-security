namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoTreeNodeByAplicacionReponseDto
    {
        public string Key { get; set; }
        public string Label { get; set; }
        //public string Data { get; set; }
        public RecursoTreeNodeByAplicacionDataDto Data { get; set; }
        public string Icon { get; set; }
        public List<RecursoTreeNodeByAplicacionReponseDto> Children { get; set; } = new List<RecursoTreeNodeByAplicacionReponseDto>();
    }

    public class RecursoTreeNodeByAplicacionDataDto
    {
        public int RecursoId { get; set; }
        public int RecursoPadreId { get; set; }
    }

}
