using Facturacion.Dominio._01.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructura._02.Configuraciones
{
   
    public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
    {
        public void Configure(EntityTypeBuilder<Factura> builder)
        {
            builder.ToTable("Facturas");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.NumeroFactura)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(f => f.FechaEmision)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(f => f.FechaVencimiento)
                .HasColumnType("date");

            builder.Property(f => f.SubTotal)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(f => f.Impuesto)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(f => f.Total)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(f => f.Estado)
                .IsRequired()
                .HasMaxLength(1)
                .HasDefaultValue("A")
                .HasConversion(
                    v => v.ToString(),
                    v => v);

            builder.Property(f => f.UsuarioCreacion)
                .IsRequired()
                .HasMaxLength(100);

            // Relaciones
            builder.HasOne(f => f.Cliente)
                .WithMany(c => c.Facturas)
                .HasForeignKey(f => f.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(f => f.Detalles)
                .WithOne(d => d.Factura)
                .HasForeignKey(d => d.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices
            builder.HasIndex(f => f.NumeroFactura)
                .IsUnique();

            builder.HasIndex(f => new { f.ClienteId, f.FechaEmision })
                .IsDescending(false, true);

            builder.HasIndex(f => f.FechaEmision);
        }
    }
}
