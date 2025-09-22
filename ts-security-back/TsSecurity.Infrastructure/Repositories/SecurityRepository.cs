using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.DTOs.Security;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class SecurityRepository : ISecurityRepository
    {
        protected readonly TsSecurityDbContext _context;

        public SecurityRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<LoginDto?> GetLogin(int usuarioId, CancellationToken cancellationToken)
        {
            var result = await _context.Usuario
                 .Where(u => u.Id == usuarioId && !u.EsEliminado)
                 .Select(u => new LoginDto
                 {
                     Id = u.Id,
                     NombreUsuario = u.Login,
                     NombreCompleto = u.Nombres + " "+u.ApellidoPaterno+" "+u.ApellidoMaterno,
                     UsarMFA = u.UsarMFA,
                     MfaHabilitado = u.MfaHabilitado,
                     EmpresaId = u.EmpresaId,
                     NombreEmpresa = u.Empresa.RazonSocial
                 })
                 .AsNoTracking()
                 .FirstOrDefaultAsync(cancellationToken);

            if (result is not null)
            {
                var rol = await _context.UsuarioRol
                     .Include(x=>x.Rol)
                     .Where(x =>x.UsuarioId == result.Id).FirstOrDefaultAsync(cancellationToken);
                
                if (rol is not null)
                {
                    result.RolId = rol.RolId;
                    result.NombreRol = rol.Rol.Nombre;
                }
            }

            return result;
        }

        public async Task<List<string>> GetAccionesByRecurso(string codigoRecurso)
        {
            var acciones = await _context.Accion
                        .Include(a => a.Recurso)
                        .Where(a => a.Recurso.Codigo == codigoRecurso && !a.EsEliminado)
                        .Select(a => a.Codigo)
                        .Distinct()
                        .ToListAsync();

            return acciones;
        }

        public async Task<bool> TienePermiso(int usuarioId, string accion, string recurso)
        {
            var rolIds = await _context.UsuarioRol
                .Where(ur => ur.UsuarioId == usuarioId)
                .Select(ur => ur.RolId)
                .ToListAsync();

            if (!rolIds.Any()) return false;

            return true;
        }

    }
}
