using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Mfa;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IUsuarioMfaService
    {
        Task<Response<MfaConfiguraResponseDto>> GenerarConfiguracionMfaAsync(int usuarioId, CancellationToken cancellationToken);

        Task<Response<bool>> HabilitarMfaAsync(int usuarioId, string codigo, CancellationToken cancellationToken);

        Task<Response<bool>> DeshabilitarMfaAsync(int usuarioId, string codigo, CancellationToken cancellationToken);

        Task<Response<bool>> ValidarCodigoMfaAsync(int usuarioId, string codigo, CancellationToken cancellationToken);
    }
}
