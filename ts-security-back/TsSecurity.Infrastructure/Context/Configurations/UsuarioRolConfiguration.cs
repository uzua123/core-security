using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
    {
        public void Configure(EntityTypeBuilder<UsuarioRol> builder)
        {
            builder.ToTable("UsuarioRol");
            builder.HasKey(b => b.Id);
            //builder.HasKey(b => new { b.Id, b.RolId, b.UsuarioId });


            builder.Property(b => b.FechaAsignacion)
               .IsRequired()
               .HasColumnType("datetime");

            builder.Property(b => b.FechaInicio)
               .IsRequired()
               .HasColumnType("datetime");

            builder.Property(b => b.FechaExpiracion)
               .HasColumnType("datetime");



            // Auditoria
            builder.Property(b => b.FechaCreacion)
               .IsRequired()
               .HasDefaultValueSql("getdate()")
               .HasColumnType("datetime");

            builder.Property(b => b.UsuarioCreacion)
               .IsRequired()
               .HasColumnType("nvarchar(100)");

            builder.Property(b => b.FechaModificacion)
                .HasColumnType("datetime");

            builder.Property(b => b.UsuarioModificacion)
               .HasColumnType("nvarchar(100)");



            builder.HasOne(c => c.Usuario)
             .WithMany(p => p.UsuarioRoles)
             .HasForeignKey(c => c.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Rol)
             .WithMany(p => p.UsuarioRoles)
             .HasForeignKey(c => c.RolId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}