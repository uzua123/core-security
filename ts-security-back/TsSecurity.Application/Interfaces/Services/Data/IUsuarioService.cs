using TsSecurity.Application.DTOs.Usuario;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IUsuarioService
    {
        Task<Response<int>> CreateAsync(UsuarioCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(UsuarioUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<UsuarioByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<UsuarioPaginatedDto>>> GetPaginatedAsync(UsuarioPaginatedRequest request, CancellationToken cancellationToken);
        Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken);

        Task<Response<bool>> EnviarCorreoBienvenidaAsync(UsuarioCorreoBienvenidaRequest request, CancellationToken cancellationToken);



    }
}
