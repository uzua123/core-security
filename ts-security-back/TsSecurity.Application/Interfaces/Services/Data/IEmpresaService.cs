using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Empresa;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IEmpresaService
    {
        Task<Response<int>> CreateAsync(EmpresaCreateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> UpdateAsync(EmpresaUpdateRequestDto request, CancellationToken cancellationToken);
        Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Response<EmpresaByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Response<PaginatedList<EmpresaPaginatedDto>>> GetPaginatedAsync(EmpresaPaginatedRequest request, CancellationToken cancellationToken);

        Task<Response<List<SelectItemDto>>> GetSelectItemsAsync(CancellationToken cancellationToken);

    }
}
