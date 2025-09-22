using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    internal class AplicacionRepository : IAplicacionRepository
    {
        protected readonly TsSecurityDbContext _context;

        public AplicacionRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerarNuevoCodigoPorEmpresaAsync(int empresaId,CancellationToken cancellationToken)
        {
            string ultimoCodigo = await _context.Aplicacion
                .AsNoTracking()
                .Where(r => r.EmpresaId == empresaId)
                .OrderByDescending(r => r.Codigo)
                .Select(r => r.Codigo)
                .FirstOrDefaultAsync(cancellationToken);

            int nuevoCorrelativo = 1;
            if (!string.IsNullOrEmpty(ultimoCodigo) && int.TryParse(ultimoCodigo, out int parsed))
            {
                nuevoCorrelativo = parsed + 1;
            }

            return nuevoCorrelativo.ToString("D6");
        }


        public async Task<ExcelDatoGeneralDto?> GetDatosParaExcelAsync(int empresaId, int aplicacionId, CancellationToken cancellationToken)
        {
            var result = await _context.Aplicacion
            .Where(a => a.Id == aplicacionId && a.EmpresaId == empresaId)
            .Select(a => new ExcelDatoGeneralDto
            {
                Empresa = a.Empresa.RazonSocial,
                Aplicacion = a.Nombre,
                Version = a.Version ?? string.Empty
            })
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

            return result; 
        }

        public async Task<PaginatedList<AplicacionPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from a in _context.Aplicacion
                        join p in _context.Parametro
                            on a.Estado equals (int?)p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin
                            .Where(p => p.CodigoPadreParametro == ParametroConstant.ESTADO)
                            .DefaultIfEmpty()
                        where !a.EsEliminado
                        select new AplicacionPaginatedDto
                        {
                            Id = a.Id,
                            Nombre = a.Nombre,
                            Empresa = a.Empresa.RazonSocial,
                            Estado = a.Estado,
                            NombreEstado = estado != null ? estado.NombreParametro : "Desconocido"
                        };

            var result = await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.Nombre,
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

        
    }
}