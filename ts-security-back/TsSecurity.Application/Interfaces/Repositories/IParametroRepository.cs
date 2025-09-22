using TsSecurity.Application.DTOs.Parametro;

namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IParametroRepository
    {
        Task<List<ParametroByCodigoPadreDto>> GetSelectByCodigoPadre(string codigoPadre,CancellationToken cancellationToken);

    }
}
