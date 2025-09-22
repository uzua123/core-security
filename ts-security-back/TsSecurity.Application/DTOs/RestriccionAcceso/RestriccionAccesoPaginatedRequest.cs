namespace TsSecurity.Application.DTOs.RestriccionAcceso
{
    public class RestriccionAccesoPaginatedRequest:PaginatedRequest
    {
        public int UsuarioId { get; set; } = 0;
    }
}
