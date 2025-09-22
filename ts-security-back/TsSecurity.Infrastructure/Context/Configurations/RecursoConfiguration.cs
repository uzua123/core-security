using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class RecursoConfiguration : IEntityTypeConfiguration<Recurso>
    {
        public void Configure(EntityTypeBuilder<Recurso> builder)
        {
            builder.ToTable("Recurso");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Codigo)
               .IsRequired()
               .HasColumnType("nvarchar(6)");

            builder.Property(b => b.Nombre)
               .IsRequired()
               .HasColumnType("nvarchar(100)");

            builder.Property(b => b.Descripcion)
               .HasColumnType("nvarchar(100)");

            builder.Property(b => b.EnlaceEnrutador)
               .HasColumnType("nvarchar(150)");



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


            builder.HasOne(c => c.Aplicacion)
             .WithMany(p => p.Recursos)
             .HasForeignKey(c => c.AplicacionId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.RecursoPadre)
             .WithMany()
             .HasForeignKey(c => c.RecursoPadreId)
             .OnDelete(DeleteBehavior.Restrict);

        }
    }
}