using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Parametro;

namespace TsSecurity.Application.Interfaces.Services.Data
{
    public interface IParametroService
    {
        Task<Response<List<ParametroByCodigoPadreDto>>> GetSelectByCodigoPadreAsync(string codigoPadre, CancellationToken cancellationToken);
    }
}
