using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class RecuperacionContraseniaConfiguration : IEntityTypeConfiguration<RecuperacionContrasenia>
    {
        public void Configure(EntityTypeBuilder<RecuperacionContrasenia> builder)
        {
            builder.ToTable("RecuperacionContrasenia");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Token)
               .IsRequired()
               .HasColumnType("nvarchar(255)");

            builder.Property(b => b.FechaSolicitud)
               .IsRequired()
               .HasDefaultValueSql("getdate()")
               .HasColumnType("datetime");

            builder.Property(b => b.FechaExpiracion)
               .IsRequired()
               .HasColumnType("datetime");

            builder.Property(b => b.EsUsado)
               .HasDefaultValue(false);

            builder.Property(b => b.FechaUso)
                .HasColumnType("datetime");





            builder.HasOne(c => c.Usuario)
              .WithMany(p => p.RecuperacionContrasenias)
              .HasForeignKey(c => c.UsuarioId)
              .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
