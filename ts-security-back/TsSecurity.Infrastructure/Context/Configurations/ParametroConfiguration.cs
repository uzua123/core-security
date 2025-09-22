using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Infrastructure.Context.Configurations
{
    public class ParametroConfiguration : IEntityTypeConfiguration<Parametro>
    {
        public void Configure(EntityTypeBuilder<Parametro> builder)
        {
            builder.ToTable("Parametro");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.CodigoParametro)
               //.IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.NombreParametro)
               .IsRequired()
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.DescripcionParametro)
               .IsRequired()
               .HasColumnType("nvarchar(150)");

            builder.Property(b => b.ValorParametro)
               .HasColumnType("nvarchar(50)");

            builder.Property(b => b.ValorEnteroParametro)
               .HasColumnType("int");

            builder.Property(b => b.PorDefectoParametro)
               .HasDefaultValue(false);

            builder.Property(b => b.CodigoPadreParametro)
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



            // Añade esto para evitar que EF intente usar "ParametroId"
            //builder.Ignore(e => e.EstadoParametro);
            //builder.HasOne(e => e.EstadoParametro)
            //       .WithMany()
            //       .HasForeignKey(e => e.Estado)
            //       .HasPrincipalKey(p => p.ValorEnteroParametro)
            //       .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
