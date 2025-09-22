using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Auth;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IAuthService
    {
        Task<Response<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken);
    }
}
