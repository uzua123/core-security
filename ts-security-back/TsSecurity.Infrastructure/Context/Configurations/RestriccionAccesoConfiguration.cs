using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class RestriccionAccesoConfiguration : IEntityTypeConfiguration<RestriccionAcceso>
    {
        public void Configure(EntityTypeBuilder<RestriccionAcceso> builder)
        {
            builder.ToTable("RestriccionAcceso");
            builder.HasKey(b => b.Id);


            builder.Property(b => b.FechaInicio)
               .IsRequired()
               .HasColumnType("datetime");

            builder.Property(b => b.FechaFin)
               .HasColumnType("datetime");



            // Auditoria
            builder.Property(b => b.Estado)
              .HasColumnType("tinyint");

            builder.Property(b => b.EsEliminado)
               .HasDefaultValue(false);

            builder.Property(b => b.RowVersion)
                .IsRowVersion()
                .HasColumnType("rowversion");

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
             .WithMany(p => p.UsuarioRestriccionAccesos)
             .HasForeignKey(c => c.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}