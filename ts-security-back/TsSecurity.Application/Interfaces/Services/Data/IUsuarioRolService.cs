using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.UsuarioRol;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IUsuarioRolService
    {
        Task<Response<int>> CreateAsync(UsuarioRolCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(UsuarioRolUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<UsuarioRolByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<UsuarioRolPaginatedDto>>> GetPaginatedAsync(UsuarioRolPaginatedRequest request, CancellationToken cancellationToken);
    }
}
