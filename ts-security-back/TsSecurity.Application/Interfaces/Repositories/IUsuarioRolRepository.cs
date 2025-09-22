using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.UsuarioRol;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IUsuarioRolRepository
    {
        Task<PaginatedList<UsuarioRolPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<UsuarioRolByIdDto> GetById(int id, CancellationToken cancellationToken);

    }
}