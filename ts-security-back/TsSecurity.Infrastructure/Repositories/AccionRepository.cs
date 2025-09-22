using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Accion;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    public class AccionRepository : IAccionRepository
    {
        protected readonly TsSecurityDbContext _context;

        public AccionRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<AccionPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from e in _context.Accion
                        join p in _context.Parametro
                            on e.Estado equals (int?)p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin
                            .Where(p => p.CodigoPadreParametro == ParametroConstant.ESTADO)
                            .DefaultIfEmpty()
                        join ta in _context.Parametro
                            on e.TipoAccion equals (int?)ta.ValorEnteroParametro into tipoAccionJoin
                        from tipoAccion in tipoAccionJoin
                            .Where(ta => ta.CodigoPadreParametro == ParametroConstant.TIPO_ACCION)
                            .DefaultIfEmpty()
                        where !e.EsEliminado
                        select new AccionPaginatedDto
                        {
                            Id = e.Id,
                            TipoAccion = estado != null ? tipoAccion.NombreParametro : "Desconocido",
                            Codigo = e.Codigo,
                            Nombre = e.Nombre,
                            Estado = e.Estado,
                            NombreEstado = estado != null ? estado.NombreParametro : "Desconocido"
                        };

            var result = await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.Nombre,
                            x => x.TipoAccion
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

        public async Task<string> GenerarNuevoCodigoAsync(int aplicacionId, CancellationToken cancellationToken)
        {
            var ultimoCodigo = await _context.Accion
                .AsNoTracking()
                .Where(a => !string.IsNullOrEmpty(a.Codigo) && a.Recurso.AplicacionId == aplicacionId)
                .OrderByDescending(a => a.Codigo)
                .Select(a => a.Codigo)
                .FirstOrDefaultAsync(cancellationToken);

            int nuevoNumero = 1;

            if (!string.IsNullOrEmpty(ultimoCodigo) && int.TryParse(ultimoCodigo, out int numero))
            {
                nuevoNumero = numero + 1;
            }

            return nuevoNumero.ToString("D6");
        }

        public async Task<int> GenerarNuevoOrdenByRecursoAsync(int recursoId, CancellationToken cancellationToken)
        {
            int? maxOrden = await _context.Accion
                .AsNoTracking()
                .Where(r => r.RecursoId == recursoId)
                .MaxAsync(r => (int?)r.Orden, cancellationToken);

            return (maxOrden ?? 0) + 1;
        }

        public async Task<List<ExportarExcelAccionDto>> GetAccionesExportExcel(int aplicacionId, CancellationToken cancellationToken)
        {
            var result = await (from a in _context.Accion
                                join r in _context.Recurso on a.RecursoId equals r.Id
                                where !a.EsEliminado && !r.EsEliminado && r.AplicacionId == aplicacionId
                                join ta in _context.Parametro
                                    on a.TipoAccion equals (int?)ta.ValorEnteroParametro into tipoAccionJoin
                                from tipoAccion in tipoAccionJoin
                                    .Where(ta => ta.CodigoPadreParametro == ParametroConstant.TIPO_ACCION)
                                    .DefaultIfEmpty()
                                select new ExportarExcelAccionDto
                                {
                                    Recurso = $"{r.Codigo} - {r.Nombre}",
                                    Codigo = a.Codigo,
                                    Nombre = a.Nombre,
                                    Orden = a.Orden.ToString(),
                                    TipoAccion = tipoAccion != null ? $"{tipoAccion.CodigoParametro} - {tipoAccion.NombreParametro}" : string.Empty,
                                    Eliminar = a.Estado == 1 ? "NO" : "SI",
                                    Resultado = string.Empty,
                                    Mensaje = string.Empty
                                }).ToListAsync(cancellationToken);

            return result;
        }


    }
}