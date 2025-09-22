using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
    {
        public void Configure(EntityTypeBuilder<Permiso> builder)
        {
            builder.ToTable("Permiso");
            //builder.HasKey(b => b.Id);
            builder.HasKey(b => new { b.AccionId, b.RolId });

            builder.Property(b => b.FechaCreacion)
               .IsRequired()
               .HasDefaultValueSql("getdate()")
               .HasColumnType("datetime");

            builder.Property(b => b.UsuarioCreacion)
               .IsRequired()
               .HasColumnType("nvarchar(100)");


            builder.HasOne(c => c.Accion)
             .WithMany(p => p.Permisos)
             .HasForeignKey(c => c.AccionId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Rol)
             .WithMany(p => p.Permisos)
             .HasForeignKey(c => c.RolId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
