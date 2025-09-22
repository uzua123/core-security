using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class AplicacionConfiguration : IEntityTypeConfiguration<Aplicacion>
    {
        public void Configure(EntityTypeBuilder<Aplicacion> builder)
        {
            builder.ToTable("Aplicacion");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Codigo)
               .IsRequired()
               .HasColumnType("nvarchar(6)");

            builder.Property(b => b.Nombre)
               .IsRequired()
               .HasColumnType("nvarchar(100)");

            builder.Property(b => b.Descripcion)
               .HasColumnType("nvarchar(255)");

            builder.Property(b => b.Version)
               .HasColumnType("nvarchar(50)");


            // Auditoria

            builder.Property(b => b.Estado)
               .HasColumnType("tinyint");

            builder.Property(b => b.EsEliminado)
               .HasDefaultValue(false);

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

            builder.Property(b => b.RowVersion)
                .IsRowVersion()
                .HasColumnType("rowversion");

            builder.HasOne(c => c.Empresa)
              .WithMany(p => p.Aplicaciones)
              .HasForeignKey(c => c.EmpresaId)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}