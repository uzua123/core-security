using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TsSecurity.Application.DTOs.Dashboard;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        protected readonly TsSecurityDbContext _context;

        public DashboardRepository(TsSecurityDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardResumenDto> GetResumen(CancellationToken cancellationToken)
        {
            var totalEmpresas = await _context.Empresa
                .Where(e => !e.EsEliminado && e.Estado == 1)
                .CountAsync(cancellationToken);

            var totalAplicaciones = await _context.Aplicacion
                .Where(a => !a.EsEliminado && a.Estado == 1)
                .CountAsync(cancellationToken);

            var totalRoles = await _context.Rol
                .Where(r => !r.EsEliminado && r.Estado == 1)
                .CountAsync(cancellationToken);

            var totalUsuarios = await _context.Usuario
                .Where(u => !u.EsEliminado && u.Estado == 1)
                .CountAsync(cancellationToken);

            return new DashboardResumenDto
            {
                TotalEmpresas = totalEmpresas,
                TotalAplicaciones = totalAplicaciones,
                TotalRoles = totalRoles,
                TotalUsuarios = totalUsuarios
            };
        }

        public async Task<UsuariosActivosAnualDto> GetUsuariosActivosAnualesAsync(CancellationToken cancellationToken)
        {
            var anioActual = DateTime.Now.Year;

            var usuariosPorMes = await _context.Usuario
                .Where(u => !u.EsEliminado && u.Estado == 1 && u.FechaCreacion.Year == anioActual)
                .GroupBy(u => u.FechaCreacion.Month)
                .Select(g => new
                {
                    Mes = g.Key,
                    Total = g.Count()
                })
                .ToListAsync(cancellationToken);

            var cultura = new CultureInfo("es-ES");

            var meses = Enumerable.Range(1, 12)
                .Select(mes => new UsuariosActivosMesDto
                {
                    Mes = cultura.TextInfo.ToTitleCase(new DateTime(anioActual, mes, 1).ToString("MMMM", cultura)),
                    Total = usuariosPorMes.FirstOrDefault(x => x.Mes == mes)?.Total ?? 0
                })
                .ToList();

            return new UsuariosActivosAnualDto
            {
                Anio = anioActual,
                Meses = meses
            };
        }

        public async Task<List<PorcentajeUsoAplicacionDto>> GetPorcentajeUsoAplicacion(CancellationToken cancellationToken)
        {
            // Paso 1: Total de usuarios activos registrados en la base de datos
            var totalUsuariosActivos = await _context.Usuario
                .Where(u => !u.EsEliminado && u.Estado == 1)
                .Select(u => u.Id)
                .Distinct()
                .CountAsync(cancellationToken);

            // Paso 2: Lista de aplicaciones con la cantidad de usuarios únicos activos que usan esa app
            var aplicacionesConUsuarios = await _context.Empresa
                .Where(a => !a.EsEliminado)
                .Select(a => new
                {
                    a.RazonSocial,
                    //a.Descripcion,
                    UsuarioIds = a.Roles
                        .SelectMany(r => r.UsuarioRoles)
                        .Where(ur => !ur.Usuario.EsEliminado && ur.Usuario.Estado == 1)
                        .Select(ur => ur.UsuarioId)
                        .Distinct()
                })
                .ToListAsync(cancellationToken);

            // Paso 3: Armar el resultado con cálculo proporcional sobre el total de usuarios registrados
            var resultado = aplicacionesConUsuarios
                .Select(a => new PorcentajeUsoAplicacionDto
                {
                    NombreAplicacion = a.RazonSocial,
                    //Descripcion = a.Descripcion ,
                    Descripcion = "",
                    TotalUsuarios = a.UsuarioIds.Count(),
                    Porcentaje = totalUsuariosActivos == 0
                        ? 10
                        : (int)Math.Round((double)a.UsuarioIds.Count() * 100 / totalUsuariosActivos)
                })
                .OrderByDescending(a => a.Porcentaje)
                .ToList();

            return resultado;
        }



    }
}
