using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Usuario;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    internal class UsuarioRepository : IUsuarioRepository
    {
        protected readonly TsSecurityDbContext _context;

        public UsuarioRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<UsuarioPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var query = from u in _context.Usuario
                        join p in _context.Parametro
                            on u.Estado equals p.ValorEnteroParametro into estadoJoin
                        from estado in estadoJoin
                            .Where(e => e.CodigoPadreParametro == ParametroConstant.ESTADO)
                            .DefaultIfEmpty()
                        join pmfa in _context.Parametro
                            on u.TipoMFA equals pmfa.ValorEnteroParametro into tipoMFAJoin
                        from tipoMFA in tipoMFAJoin
                            .Where(t => t.CodigoPadreParametro == ParametroConstant.TIPO_MFA)
                            .DefaultIfEmpty()
                        where !u.EsEliminado 
                        select new UsuarioPaginatedDto
                        {
                            Id = u.Id,
                            NombreCompleto = u.Nombres+" "+ u.ApellidoPaterno+" "+ u.ApellidoMaterno,
                            Empresa = u.Empresa.RazonSocial,
                            Correo = u.Correo,
                            UsarMFA = u.UsarMFA,
                            MfaHabilitado = u.MfaHabilitado,
                            TipoMFA = tipoMFA != null ? tipoMFA.NombreParametro : "-",
                            Estado = u.Estado,
                            NombreEstado = estado != null ? estado.NombreParametro : "Desconocido"
                        };

            var result = await query.ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.NombreCompleto,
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
            //result.Items = result.Items
            //    .Select((item, index) => {
            //        item.NumeroFila = startRow + index;
            //        return item;
            //    })
            //    .ToList();
            return result;
        }

        public async Task<List<SelectItemDto>> GetSelectByEmpresa(int idEmpresa, CancellationToken cancellationToken)
        {
            var result = await _context.Usuario
                          .AsNoTracking()
                          .Where(u => !u.EsEliminado && u.Estado > 0 && u.EmpresaId == idEmpresa)
                          .Select(u => new SelectItemDto
                          {
                              Id = u.Id,
                              Descripcion = u.Nombres + " " + u.ApellidoPaterno + " " + u.ApellidoMaterno
                          })
                        .ToListAsync(cancellationToken);

            return result;
        }


        public async Task<List<ExportarExcelUsuarioDto>> GetUsuariosExportExcel(int empresaId, CancellationToken cancellationToken)
        {
            var usuarios = await _context.Usuario
                .AsNoTracking()
                .Where(u => !u.EsEliminado && u.EmpresaId == empresaId)
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Select(u => new ExportarExcelUsuarioDto
                {
                    Login = u.Login,
                    Nombres = u.Nombres,
                    ApellidoPaterno = u.ApellidoPaterno,
                    ApellidoMaterno = u.ApellidoMaterno,
                    Mail = u.Correo ?? string.Empty,
                    Rol = u.UsuarioRoles
                        .Where(ur => ur.Rol != null)
                        .Select(ur => $"{ur.Rol.Codigo} - {ur.Rol.Nombre}")
                        .FirstOrDefault() ?? string.Empty, 
                    Bloqueado = u.Estado == 1 ? "NO" : "SI",
                    Resultado = string.Empty,
                    Mensaje = string.Empty
                })
                .ToListAsync(cancellationToken);

            return usuarios;
        }




    }
}