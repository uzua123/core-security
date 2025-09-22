using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.DTOs.Parametro;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class ParametroRepository : IParametroRepository
    {
        protected readonly TsSecurityDbContext _context;

        public ParametroRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<List<ParametroByCodigoPadreDto>> GetSelectByCodigoPadre(string codigoPadre, CancellationToken cancellationToken)
        {
            var result = await _context.Parametro
                          .Where(p => !p.EsEliminado && p.Estado > 0 && p.CodigoPadreParametro == codigoPadre)
                          .Select(p => new ParametroByCodigoPadreDto
                          {
                              Codigo = p.CodigoParametro ?? string.Empty,
                              Nombre = p.NombreParametro,
                              Valor = p.ValorParametro ?? string.Empty,
                              ValorEntero = p.ValorEnteroParametro ?? 0
                          })
                        .ToListAsync(cancellationToken);

            return result;
        }
    }
}
