using Facturacion.Dominio._01.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructura._02.Configuraciones
{
    
    public class CiudadConfiguration : IEntityTypeConfiguration<Ciudad>
    {
        public void Configure(EntityTypeBuilder<Ciudad> builder)
        {
            builder.ToTable("Ciudades");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Departamento)
                .HasMaxLength(100);

            builder.Property(c => c.Pais)
                .HasMaxLength(100);

            builder.Property(c => c.Activo)
                .IsRequired()
                .HasDefaultValue(true);
        }
    }
}
