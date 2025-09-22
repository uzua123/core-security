using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    public class RecursoRepository : IRecursoRepository
    {
        protected readonly TsSecurityDbContext _context;

        public RecursoRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<RecursoPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from m in _context.Recurso
                        join p in _context.Parametro
                            on m.Estado equals p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin
                            .Where(p => p.CodigoPadreParametro == ParametroConstant.ESTADO)
                            .DefaultIfEmpty()
                        join tr in _context.Parametro
                            on m.TipoRecurso equals (int?)tr.ValorEnteroParametro into tipoJoin
                        from tipo in tipoJoin
                            .Where(tr => tr.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO)
                            .DefaultIfEmpty()
                        where !m.EsEliminado
                        select new RecursoPaginatedDto
                        {
                            Id = m.Id,
                            Nombre = m.Nombre,
                            Aplicacion = m.Aplicacion.Nombre,
                            RecursoPadre = m.RecursoPadre != null ? m.RecursoPadre.Nombre : "-",
                            Tipo = tipo != null ? tipo.NombreParametro : "Desconocido",
                            Orden = m.Orden,
                            Estado = m.Estado,
                            NombreEstado = estado != null ? estado.NombreParametro : "Desconocido"
                        };

            var result = await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.Nombre,
                            x => x.Aplicacion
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

        public async Task<List<RecursoByAplicacionDto>> GetRecursoByAplicacion(int idAplicacion, CancellationToken cancellationToken)
        {
            var recursos = await _context.Recurso.AsNoTracking()
                        .Include(m => m.Acciones)
                        .Where(m => !m.EsEliminado && m.Estado > 0 && m.AplicacionId == idAplicacion)
                        .ToListAsync(cancellationToken);
            
                        var result = recursos.Select(m => new RecursoByAplicacionDto
                         {
                             Id = m.Id,
                             NombreMenu = m.Nombre,
                             MenuPadreId = m.RecursoPadreId,
                             Orden = m.Orden,
                             Acciones = m.Acciones
                                .Where(ma => !ma.EsEliminado && ma.Estado > 0)
                                .Select(ma => new RecursoByAplicacionAccionDto
                                {
                                    Id = ma.Id,
                                    NombreAccion = ma.Nombre
                                })
                                .ToList()
                        }).ToList();

            return result;
        }

        public async Task<List<RecursoAccionesTreeNodeByAplicacionDto>> GetRecursoAccionesByAplicacion2(int idAplicacion, CancellationToken cancellationToken)
        {
            var query = from m in _context.Recurso
                        join tr in _context.Parametro
                            on m.TipoRecurso equals tr.ValorEnteroParametro into tipoJoin
                        from tipo in tipoJoin
                            .Where(tr => tr.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO)
                        where !m.EsEliminado
                           && m.Estado > 0
                           && m.AplicacionId == idAplicacion
                        select new RecursoAccionesTreeNodeByAplicacionDto
                        {
                            Id = m.Id,
                            Nombre = m.Nombre,
                            RecursoPadreId = m.RecursoPadreId,
                            Orden = m.Orden,
                            Icono = tipo.DescripcionParametro ?? "pi pi-question",
                            Acciones = m.Acciones
                                .Where(a => !a.EsEliminado && a.Estado > 0)
                                .Select(a => new RecursoTreeNodeAccionByAplicacionDto
                                {
                                    Id = a.Id,
                                    Nombre = a.Nombre
                                })
                                .ToList()
                        };

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<List<RecursoTreeNodeByAplicacionDto>> GetRecursoTreeNodeByAplicacion(int idAplicacion, CancellationToken cancellationToken)
        {
            var query = from m in _context.Recurso
                        join tr in _context.Parametro
                            on m.TipoRecurso equals tr.ValorEnteroParametro into tipoJoin
                        from tipo in tipoJoin
                            .Where(tr => tr.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO)
                        where !m.EsEliminado
                           && m.AplicacionId == idAplicacion
                        select new RecursoTreeNodeByAplicacionDto
                        {
                            Id = m.Id,
                            Nombre = m.Orden.ToString()+" - "+ m.Nombre,
                            RecursoPadreId = m.RecursoPadreId,
                            Orden = m.Orden,
                            Icono = tipo.DescripcionParametro ?? "pi pi-question"
                        };

            return await query.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<RecursoByIdDto> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _context.Recurso
                        .AsNoTracking()
                        .Where(r => r.Id == id)
                        .Select(r => new RecursoByIdDto
                        {
                            Id = r.Id,
                            EmpresaId = r.Aplicacion.EmpresaId,
                            AplicacionId = r.AplicacionId,
                            RecursoPadreId = r.RecursoPadreId,
                            Nombre = r.Nombre,
                            Descripcion = r.Descripcion,
                            TipoRecurso = r.TipoRecurso,
                            EnlaceEnrutador = r.EnlaceEnrutador,
                            Orden = r.Orden,
                            Estado = r.Estado
                        })
                        .FirstOrDefaultAsync(cancellationToken);

            return result;
        }

        public async Task<List<SelectItemDto>> GetSelectByAplicacion(int aplicacionId, CancellationToken cancellationToken)
        {
            var result = await _context.Recurso.AsNoTracking()
                          .Where(r => !r.EsEliminado && r.Estado > 0 && r.AplicacionId == aplicacionId)
                          .Select(r => new SelectItemDto
                          {
                              Id = r.Id,
                              Descripcion = r.Nombre
                          })
                        .ToListAsync(cancellationToken);

            return result;
        }

        public async Task<string> GenerarNuevoCodigoPorAplicacionAsync(int aplicacionId, CancellationToken cancellationToken)
        {
            string ultimoCodigo = await _context.Recurso
                .AsNoTracking()
                .Where(r => r.AplicacionId == aplicacionId)
                .OrderByDescending(r => r.Codigo)
                .Select(r => r.Codigo)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            int nuevoCorrelativo = 1;
            if (!string.IsNullOrEmpty(ultimoCodigo) && int.TryParse(ultimoCodigo, out int parsed))
            {
                nuevoCorrelativo = parsed + 1;
            }

            return nuevoCorrelativo.ToString("D6");
        }

        public async Task<int> GenerarNuevoOrdenByPadreYAplicacionAsync(int? recursoPadreId, int aplicacionId, CancellationToken cancellationToken)
        {
            var query = _context.Recurso
                .AsNoTracking()
                .Where(r => r.AplicacionId == aplicacionId);

            query = recursoPadreId == null
                ? query.Where(r => r.RecursoPadreId == null)
                : query.Where(r => r.RecursoPadreId == recursoPadreId);

            int? maxOrden = await query.MaxAsync(r => (int?)r.Orden, cancellationToken);
            return (maxOrden ?? 0) + 1;
        }


        public async Task<List<RecursoMenuByRolDto>> GetRecursosMenuPermitidosPorRolAsync(int rolId)
        {
            return await _context.Recurso
                .Where(r => r.TipoRecurso == 1 
                    && r.Acciones.Any(a => a.Permisos.Any(p => p.RolId == rolId)))
                .Select(r => new RecursoMenuByRolDto
                {
                    RecursoId = r.Id,
                    RecursoPadreId = r.RecursoPadreId,
                    Codigo = r.Codigo,
                    Nombre = r.Nombre,
                    Descripcion = r.Descripcion,
                    EnlaceEnrutador = r.EnlaceEnrutador,
                    Orden = r.Orden
                })
                .OrderBy(dto => dto.Orden).ThenBy(dto => dto.Nombre)
                .ToListAsync();
        }

        public async Task<List<ExportarExcelRecursoDto>> GetRecursosExportExcel(int aplicacionId, CancellationToken cancellationToken)
        {
            var result = await (
                from m in _context.Recurso
                where !m.EsEliminado && m.AplicacionId == aplicacionId
                join tr in _context.Parametro
                    on m.TipoRecurso equals (int?)tr.ValorEnteroParametro into tipoJoin
                from tipo in tipoJoin
                    .Where(tr => tr.CodigoPadreParametro == ParametroConstant.TIPO_RECURSO)
                    .DefaultIfEmpty()
                select new ExportarExcelRecursoDto
                {
                    Codigo = m.Codigo,
                    Tipo = tipo != null ? $"{tipo.CodigoParametro} - {tipo.NombreParametro}" : string.Empty,
                    Nombre = m.Nombre,
                    Descripcion = m.Descripcion ?? string.Empty,
                    PerteneceA = m.RecursoPadre != null
                        ? $"{m.RecursoPadre.Codigo} - {m.RecursoPadre.Nombre}"
                        : string.Empty,
                    Orden = m.Orden.ToString(),
                    Eliminar = m.Estado == 1 ? "NO" : "SI"
                }).ToListAsync(cancellationToken);

            return result;
        }

        public async Task<List<RecursoByRolExternalDto>> GetRecursosPermitidosPorRolAsync(int aplicacionId,int rolId, CancellationToken cancellationToken)
        {
            var result = await (
                    from r in _context.Recurso
                    where !r.EsEliminado
                          && r.AplicacionId ==aplicacionId
                          && r.Acciones.Any(a => a.Permisos.Any(p => p.RolId == rolId))
                    join tr in _context.Parametro
                        on new { Tipo = (int?)r.TipoRecurso, Codigo = ParametroConstant.TIPO_RECURSO }
                        equals new { Tipo = tr.ValorEnteroParametro, Codigo = tr.CodigoPadreParametro } into tipoJoin
                    from tipo in tipoJoin.DefaultIfEmpty()
                    select new RecursoByRolExternalDto
                    {
                        RecursoId = r.Id,
                        RecursoPadreId = r.RecursoPadreId,
                        Codigo = r.Codigo,
                        Nombre = r.Nombre,
                        Descripcion = r.Descripcion,
                        EnlaceEnrutador = r.EnlaceEnrutador,
                        Orden = r.Orden,
                        CodigoTipoRecurso = tipo != null ? tipo.CodigoParametro ?? string.Empty : string.Empty,
                        NombreTipoRecurso = tipo != null ? tipo.NombreParametro : string.Empty
                    })
                    .OrderBy(dto => dto.Orden)
                    .ThenBy(dto => dto.Nombre)
                    .ToListAsync(cancellationToken);

            return result;
        }
    }
}