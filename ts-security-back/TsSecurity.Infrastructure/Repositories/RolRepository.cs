using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Rol;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    public class RolRepository : IRolRepository
    {
        protected readonly TsSecurityDbContext _context;

        public RolRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<RolPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from m in _context.Rol
                        join p in _context.Parametro
                            on m.Estado equals p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin.DefaultIfEmpty()
                        where !m.EsEliminado &&
                              (estado == null || estado.CodigoPadreParametro == ParametroConstant.ESTADO)
                        select new RolPaginatedDto
                        {
                            Id = m.Id,
                            Nombre = m.Nombre,
                            Aplicacion = "m.Aplicacion.Nombre",
                            Empresa = m.Empresa.RazonSocial,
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
                            x => x.Aplicacion,
                            x => x.Empresa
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

        public async Task<List<RolTreeNodeByEmpresaDto>> GetTreeNodeByEmpresa(int idEmpresa, CancellationToken cancellationToken)
        {
            var result = await _context.Rol
                        .AsNoTracking()
                        .Where(r => !r.EsEliminado && r.EmpresaId == idEmpresa)
                        .Select(r => new RolTreeNodeByEmpresaDto
                        {
                            Id = r.Id,
                            Nombre = r.Nombre
                        })
                        .ToListAsync(cancellationToken);

            return result;
        }

        public async Task<List<SelectItemDto>> GetAplicacionAsignadasById(int rolId, CancellationToken cancellationToken)
        {
            var result = await _context.Permiso
                            .Where(p => p.RolId == rolId &&
                                       p.Accion != null &&
                                       p.Accion.Recurso != null &&
                                       p.Accion.Recurso.Aplicacion != null)
                            .Select(p => new SelectItemDto
                            {
                                Id = p.Accion.Recurso.Aplicacion.Id,
                                Descripcion = p.Accion.Recurso.Aplicacion.Nombre
                            })
                            .Distinct()
                            .ToListAsync(cancellationToken);
            return result;
        }

        public async Task<string> GenerarNuevoCodigoAsync(int empresaId,CancellationToken cancellationToken)
        {
            var ultimoCodigo = await _context.Rol
                .AsNoTracking()
                .Where(x => x.EmpresaId == empresaId && !string.IsNullOrEmpty(x.Codigo))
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


        public async Task<List<ExportarExcelRolDto>> GetRolesExportExcel(int empresaId, CancellationToken cancellationToken)
        {
            var result = await _context.Rol
                        .AsNoTracking()
                        .Where(u => !u.EsEliminado && u.EmpresaId == empresaId)
                        .Select(u => new ExportarExcelRolDto
                        {
                            Nombre = $"{u.Codigo} - {u.Nombre}"
                        })
                        .ToListAsync(cancellationToken);

            return result;
        }

    }
}