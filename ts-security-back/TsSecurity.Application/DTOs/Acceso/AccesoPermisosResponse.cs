namespace TsSecurity.Application.DTOs.Acceso
{
    public class AccesoPermisosResponse
    {
        public string CodigoRecurso { get; set; } = string.Empty;
        public string NombreRecurso { get; set; } = string.Empty;
        public string DescripcionRecurso { get; set; } = string.Empty;

        public string CodigoTipoRecurso { get; set; }
        public string NombreTipoRecurso { get; set; }

        public List<string> Acciones { get; set; } = new List<string>();
        public List<AccesoPermisosResponse>? Items { get; set; }

    }

}
