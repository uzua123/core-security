using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class AccionConfiguration : IEntityTypeConfiguration<Accion>
    {
        public void Configure(EntityTypeBuilder<Accion> builder)
        {
            builder.ToTable("Accion");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Codigo)
               .IsRequired()
               .HasColumnType("nvarchar(6)");

            builder.Property(b => b.Nombre)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.Orden)
               .IsRequired()
               .HasColumnType("int");

            builder.Property(b => b.TipoAccion)
               .IsRequired()
               .HasColumnType("int");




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

            builder.HasOne(c => c.Recurso)
              .WithMany(p => p.Acciones)
              .HasForeignKey(c => c.RecursoId)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}