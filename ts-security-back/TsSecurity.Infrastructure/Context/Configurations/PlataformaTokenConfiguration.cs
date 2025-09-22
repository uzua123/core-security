using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class PlataformaTokenConfiguration : IEntityTypeConfiguration<PlataformaToken>
    {
        public void Configure(EntityTypeBuilder<PlataformaToken> builder)
        {
            builder.ToTable("PlataformaToken");
            builder.HasKey(b => b.Id);


            builder.Property(b => b.Token)
                .HasColumnType("nvarchar(max)");

            builder.Property(b => b.VidaToken)
                .HasColumnType("int");


            // Auditoria
            builder.Property(b => b.Estado)
               .HasColumnType("tinyint");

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

            // Relaciones
            builder.HasOne(c => c.Usuario)
              .WithMany()
              .HasForeignKey(c => c.UsuarioId)
              .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(c => c.Aplicacion)
            //  .WithMany()
            //  .HasForeignKey(c => c.AplicacionId)
            //  .OnDelete(DeleteBehavior.Restrict);


        }
    }
}