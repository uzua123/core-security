using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class HistorialAccesoConfiguration : IEntityTypeConfiguration<HistorialAcceso>
    {
        public void Configure(EntityTypeBuilder<HistorialAcceso> builder)
        {
            builder.ToTable("HistorialAcceso");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.FechaAcceso)
               .IsRequired()
               .HasDefaultValueSql("getdate()")
               .HasColumnType("datetime");

            builder.Property(b => b.LoginUsuario)
                .HasColumnType("nvarchar(50)");

            builder.Property(b => b.TipoAcceso)
               .IsRequired()
               .HasColumnType("int");

            builder.Property(b => b.Exitoso)
               .HasDefaultValue(false);

            builder.Property(b => b.DireccionIp)
                .HasColumnType("nvarchar(45)");

            builder.Property(b => b.Detalle)
               .HasColumnType("nvarchar(150)");


            builder.Property(b => b.UsuarioId)
                .HasColumnType("int");
            builder.Property(b => b.AplicacionId)
                .HasColumnType("int");
            builder.Property(b => b.EmpresaId)
                .HasColumnType("int");



            // Relaciones
            builder.HasOne(c => c.Usuario)
              .WithMany()
              .HasForeignKey(c => c.UsuarioId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Aplicacion)
              .WithMany()
              .HasForeignKey(c => c.AplicacionId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Empresa)
              .WithMany()
              .HasForeignKey(c => c.EmpresaId)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}