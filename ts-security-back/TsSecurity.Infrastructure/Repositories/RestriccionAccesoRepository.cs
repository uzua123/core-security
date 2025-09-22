using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.RestriccionAcceso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    public class RestriccionAccesoRepository : IRestriccionAccesoRepository
    {
        protected readonly TsSecurityDbContext _context;

        public RestriccionAccesoRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<RestriccionAccesoByPaginated>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, int idUsuario, CancellationToken cancellationToken)
        {
            var query = from ura in _context.RestriccionAcceso
                        join p in _context.Parametro
                            on ura.TipoMotivoId equals (int?)p.ValorEnteroParametro into tipoMotivoJoin
                        from tipoMotivo in tipoMotivoJoin
                            .Where(p => p.CodigoPadreParametro == ParametroConstant.MOTIVO_RESTRICCION)
                            .DefaultIfEmpty()
                        where !ura.EsEliminado && ura.UsuarioId == idUsuario
                        select new RestriccionAccesoByPaginated
                        {
                            Id = ura.Id,
                            Motivo = tipoMotivo != null ? tipoMotivo.NombreParametro : "Desconocido",
                            FechaInicio = ura.FechaInicio.ToString("dd/MM/yyyy"),
                            FechaFin = ura.FechaFin.ToString("dd/MM/yyyy")
                        };

            var result = await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.Motivo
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
