namespace TsSecurity.Application.DTOs.Recurso
{
    public class RecursoByIdDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public int AplicacionId { get; set; }
        public int? RecursoPadreId { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public int TipoRecurso { get; set; }
        public string? EnlaceEnrutador { get; set; }
        public int Orden { get; set; }
        public byte Estado { get; set; }
        //public List<int> Acciones { get; set; }
    }
}