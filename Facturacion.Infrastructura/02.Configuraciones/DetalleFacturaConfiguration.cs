using Facturacion.Dominio._01.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructura._02.Configuraciones
{
 
    public class DetalleFacturaConfiguration : IEntityTypeConfiguration<DetalleFactura>
    {
        public void Configure(EntityTypeBuilder<DetalleFactura> builder)
        {
            builder.ToTable("DetallesFactura");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Cantidad)
                .IsRequired()
                .HasColumnType("decimal(10,3)");

            builder.Property(d => d.PrecioUnitario)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(d => d.PorcentajeDescuento)
                .IsRequired()
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(d => d.Descuento)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(d => d.SubTotal)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(d => d.ImpuestoLinea)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(d => d.TotalLinea)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            // Validaciones
            builder.HasCheckConstraint("CK_DetallesFactura_Cantidad", "[Cantidad] > 0");

            // Relaciones
            builder.HasOne(d => d.Producto)
                .WithMany(p => p.DetallesFactura)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

       
        }
    }
}
