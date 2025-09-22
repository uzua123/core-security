using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.UsuarioRol;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.Extensions;

namespace TsSecurity.Infrastructure.Repositories
{
    internal class UsuarioRolRepository : IUsuarioRolRepository
    {
        protected readonly TsSecurityDbContext _context;

        public UsuarioRolRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<UsuarioRolByIdDto> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _context.UsuarioRol
                         .Include(ur => ur.Usuario)
                            .ThenInclude(u => u.Empresa)
                         .Include(ur => ur.Rol)
                         .Where(ur => ur.Id == id)
                         .Select(ur => new UsuarioRolByIdDto
                         {
                             Id = ur.Id,
                             IdEmpresa = ur.Usuario.EmpresaId,
                             IdAplicacion = 1,
                             IdRol = ur.RolId,
                             IdUsuario = ur.UsuarioId,
                             FechaInicio = ur.FechaInicio,
                             FechaExpiracion = ur.FechaExpiracion
                         }).FirstOrDefaultAsync(cancellationToken);

            return result;
        }

        public async Task<PaginatedList<UsuarioRolPaginatedDto>> GetPaginated(int pageNumber, int pageSize, string sortField, int sortOrder, string textSearch, CancellationToken cancellationToken)
        {
            var result = await _context.UsuarioRol
                         .Include(ur=>ur.Usuario)
                            .ThenInclude(u => u.Empresa)
                         .Include(ur=>ur.Rol)
                         .Select(ur => new UsuarioRolPaginatedDto
                         {
                             Id = ur.Id,
                             IdRol = ur.RolId,
                             Rol = ur.Rol.Nombre,
                             IdUsuario = ur.UsuarioId,
                             Usuario = ur.Usuario.Nombres + " "+ur.Usuario.ApellidoPaterno + " "+ur.Usuario.ApellidoMaterno,
                             Empresa = ur.Usuario.Empresa.RazonSocial,
                             FechaAsignacion = ur.FechaAsignacion.ToString("dd/MM/yyyy"),
                             FechaInicio = ur.FechaInicio.ToString("dd/MM/yyyy"),
                             FechaExpiracion = ur.FechaExpiracion.HasValue
                                                ? ur.FechaExpiracion.Value.ToString("dd/MM/yyyy")
                                                : "-"
                         })
                         .ToPaginatedListAsync(
                            pageNumber,
                            pageSize,
                            sortField,
                            sortOrder,
                            textSearch,
                            x => x.Usuario,
                            x => x.Rol,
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