using Facturacion.Dominio._01.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructura._02.Configuraciones
{
 
    public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.ToTable("Productos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Codigo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Descripcion)
                .HasMaxLength(1000);

            builder.Property(p => p.ExistenciaActual)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(p => p.Precio)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Activo)
                .IsRequired()
                .HasDefaultValue(true);

            // Índices
            builder.HasIndex(p => p.Codigo)
                .IsUnique();
        }
    }
}
