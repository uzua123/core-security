using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Login)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.Nombres)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.ApellidoPaterno)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.ApellidoMaterno)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.NumeroDocumento)
               .IsRequired()
               .HasColumnType("nvarchar(20)");

            builder.Property(b => b.Correo)
               //.IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.ContraseniaHash)
               .IsRequired()
               .HasColumnType("nvarchar(255)");

            builder.Property(b => b.UsarMFA)
               .HasDefaultValue(false);

            builder.Property(b => b.MfaHabilitado)
               .HasDefaultValue(false);

            builder.Property(b => b.TipoMFA)
               .IsRequired()
               .HasColumnType("tinyint");

            builder.Property(b => b.ClaveSecretaMFA)
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.UltimaValidacionLogin)
                .HasColumnType("datetime");

            builder.Property(b => b.IntentosFallidosLogin)
               .HasColumnType("int");

            builder.Property(b => b.UltimaValidacionMFA)
                .HasColumnType("datetime");

            builder.Property(b => b.IntentosFallidosMFA)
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

            builder.HasOne(c => c.Empresa)
              .WithMany(p => p.Usuarios)
              .HasForeignKey(c => c.EmpresaId)
              .OnDelete(DeleteBehavior.Restrict);

            // Índices únicos compuestos por Empresa
            builder.HasIndex(b => new { b.EmpresaId, b.Login })
                .IsUnique();

        }
    }
}