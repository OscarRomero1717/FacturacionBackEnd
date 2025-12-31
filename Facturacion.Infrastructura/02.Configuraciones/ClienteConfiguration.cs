using Facturacion.Dominio._01.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructura._02.Configuraciones
{
    
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Codigo)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Documento)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.FechaNacimiento)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(c => c.Email)
                .HasMaxLength(255);

            builder.Property(c => c.Telefono)
                .HasMaxLength(20);

            builder.Property(c => c.Direccion)
                .HasMaxLength(500);

            builder.Property(c => c.Activo)
                .IsRequired()
                .HasDefaultValue(true);

            // Relaciones
            builder.HasOne(c => c.TipoDocumento)
                .WithMany(t => t.Clientes)
                .HasForeignKey(c => c.TipoDocumentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Ciudad)
                .WithMany(ci => ci.Clientes)
                .HasForeignKey(c => c.CiudadId)
                .OnDelete(DeleteBehavior.SetNull);

            // Índices
            builder.HasIndex(c => c.Codigo)
                .IsUnique();

            builder.HasIndex(c => c.Documento)
                .IsUnique();

            builder.HasIndex(c => c.FechaNacimiento);

            // Ignorar propiedades calculadas
            builder.Ignore(c => c.NombreCompleto);
            builder.Ignore(c => c.Edad);
        }
    }
}
