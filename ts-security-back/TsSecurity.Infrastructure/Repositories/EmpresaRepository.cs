using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Empresa;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    public class EmpresaRepository : IEmpresaRepository
    {
        protected readonly TsSecurityDbContext _context;

        public EmpresaRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerarNuevoCodigoAsync(CancellationToken cancellationToken)
        {
            var ultimoCodigo = await _context.Empresa
            .AsNoTracking()
                .Where(x => !string.IsNullOrEmpty(x.Codigo))
                .OrderByDescending(x => x.Codigo)
                .Select(x => x.Codigo)
                .FirstOrDefaultAsync(cancellationToken);

            int nuevoNumero = 1;

            if (!string.IsNullOrEmpty(ultimoCodigo) && int.TryParse(ultimoCodigo, out int numero))
            {
                nuevoNumero = numero + 1;
            }

            return nuevoNumero.ToString("D6");
        }

        public async Task<PaginatedList<EmpresaPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from e in _context.Empresa
                        join p in _context.Parametro
                            on e.Estado equals (int?)p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin
                            .Where(p => p.CodigoPadreParametro == ParametroConstant.ESTADO)
                            .DefaultIfEmpty()
                        where !e.EsEliminado
                        select new EmpresaPaginatedDto
                        {
                            Id = e.Id,
                            RazonSocial = e.RazonSocial,
                            Estado = e.Estado,
                            NombreEstado = estado != null ? estado.NombreParametro : "Desconocido"
                        };

            var result= await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.RazonSocial
                        );

            // Asignar número de fila considerando paginación
            int startRow = ((pageNumber - 1) * pageSize) + 1;
            int i = 0;
            foreach (var item in result.Items)
            {
                item.NumeroFila = startRow + i;
                i++;
            }

            return result;
        }
    }
}