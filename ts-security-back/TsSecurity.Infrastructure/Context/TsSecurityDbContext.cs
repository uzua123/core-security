using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context
{
    public class TsSecurityDbContext : DbContext
    {
        public TsSecurityDbContext(DbContextOptions<TsSecurityDbContext> options)
            : base(options)
        {
        }

        // DbSet
        public DbSet<Parametro> Parametro { get; set; }
        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<Aplicacion> Aplicacion { get; set; }
        public DbSet<Recurso> Recurso { get; set; }
        public DbSet<Accion> Accion { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<Permiso> Permiso { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<RestriccionAcceso> RestriccionAcceso { get; set; }
        public DbSet<UsuarioRol> UsuarioRol { get; set; }
        public DbSet<RecuperacionContrasenia> RecuperacionContrasenia { get; set; }
        public DbSet<HistorialAcceso> HistorialAcceso { get; set; }
        public DbSet<PlataformaToken> PlataformaToken { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Aplicar configuraciones de entidades
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}