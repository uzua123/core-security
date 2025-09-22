using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Empresa;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IEmpresaRepository
    {
        Task<PaginatedList<EmpresaPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken);
        Task<string> GenerarNuevoCodigoAsync(CancellationToken cancellationToken);



    }
}
