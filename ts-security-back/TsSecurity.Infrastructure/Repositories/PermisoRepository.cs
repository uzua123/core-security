using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Permiso;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class PermisoRepository : IPermisoRepository
    {
        protected readonly TsSecurityDbContext _context;

        public PermisoRepository(TsSecurityDbContext context)
        {
            _context = context;
        }
        public async Task<List<PermisoAccionByRolDto>> GetAccionesByRol(int idRol, CancellationToken cancellationToken)
        {
            var result = await _context.Permiso
                        .Include(m => m.Accion)
                        .Where(m => m.RolId == idRol)
                        .Select(m => new PermisoAccionByRolDto
                        {
                            RecursoId = m.Accion.RecursoId,
                            AccionId = m.AccionId,
                            CodigoAccion = m.Accion.Codigo
                        })
                        .AsNoTracking()
                        .ToListAsync(cancellationToken);

            return result;
        }

        public async Task<List<ExportarExcelPermisoMatrizDto>> GetPermisoMatriz(int empresaId, CancellationToken cancellationToken)
        {
                var roles = await _context.Rol
                    .Where(r => !r.EsEliminado
                                && r.EmpresaId == empresaId
                                && r.Permisos.Any(p => p.Accion.Recurso.Aplicacion.EmpresaId == empresaId))
                    .Select(r => new
                    {
                        Id = r.Id,
                        Nombre = r.Codigo + " - " + r.Nombre
                    })
                    .ToListAsync(cancellationToken);


                // Combinaciones de Recurso-Acción
                var recursosAcciones = await _context.Recurso
                    .Include(r => r.Acciones)
                    .Where(r => !r.EsEliminado && r.Aplicacion.EmpresaId == empresaId)
                    .SelectMany(r => r.Acciones, (r, a) => new
                    {
                        RecursoCodigo = r.Codigo,
                        AccionCodigo = a.Codigo,
                        AccionNombre = a.Nombre,
                        AccionId = a.Id
                    })
                    .ToListAsync(cancellationToken);

                // Permisos existentes
                var permisos = await _context.Permiso
                    .Where(p => p.Rol.EmpresaId == empresaId)
                    .Select(p => new
                    {
                        AccionId = p.AccionId,
                        RolId = p.RolId
                    })
                    .ToListAsync(cancellationToken);

                // Construir la matriz
                var matrix = new List<ExportarExcelPermisoMatrizDto>();

                foreach (var recursoAccion in recursosAcciones)
                {
                    var fila = new ExportarExcelPermisoMatrizDto
                    {
                        RecursoAccion = $"{recursoAccion.RecursoCodigo} - {recursoAccion.AccionCodigo} / A{recursoAccion.AccionCodigo} - {recursoAccion.AccionNombre}"
                    };

                    for (int i = 0; i < roles.Count; i++)
                    {
                        var rol = roles[i];

                        // Verificar si el rol tiene permiso para esta acción
                        bool tienePermiso = permisos.Any(p => p.AccionId == recursoAccion.AccionId && p.RolId == rol.Id);

                        if (tienePermiso)
                        {
                            fila.Roles.Add(new ExportarExcelRolPermisoDto
                            {
                                RolNombre = rol.Nombre,
                                TienePermiso = "X"
                            });
                        }
                        else
                        {
                            fila.Roles.Add(new ExportarExcelRolPermisoDto
                            {
                                RolNombre = rol.Nombre,
                                TienePermiso = string.Empty
                            });
                        }
                    }

                    matrix.Add(fila);
                }

                return matrix;
        }



    }
}
