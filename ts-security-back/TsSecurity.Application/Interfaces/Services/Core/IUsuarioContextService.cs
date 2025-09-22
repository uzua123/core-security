namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IUsuarioContextService
    {
        int? UsuarioId { get; }
        string? NombreUsuario { get; }
        string? NombreCompleto { get; }
        int? RolId { get; }
        bool IsAuthenticated { get; }

    }
}
