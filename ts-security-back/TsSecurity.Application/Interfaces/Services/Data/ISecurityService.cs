using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Security;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface ISecurityService
    {
        Task<Response<LoginDto>> LoginAsync(SecurityLoginRequestDto request, CancellationToken cancellationToken);
        Task<Response<List<SecurityMenuItemDto>>> GetMenuByRolAsync(int rolId, CancellationToken cancellationToken);
        Task<Response<int>> ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken);
        Task<Response<List<string>>> GetAccionesByRecurso(AccionesByRecursoRequest request, CancellationToken cancellationToken);

        Task<Response<bool>> LogoutAsync(int usuarioId,string nombreUsuario, CancellationToken cancellationToken);

    }
}
