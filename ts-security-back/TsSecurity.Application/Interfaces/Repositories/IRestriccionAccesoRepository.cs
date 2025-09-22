using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.RestriccionAcceso;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IRestriccionAccesoRepository
    {
        Task<PaginatedList<RestriccionAccesoByPaginated>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, int idUsuario, CancellationToken cancellationToken);

    }
}