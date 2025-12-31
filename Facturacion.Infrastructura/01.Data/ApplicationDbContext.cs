using Facturacion.Dominio._01.Entidades;
using Facturacion.Infrastructura._02.Configuraciones;
using Facturacion.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace Facturacion.Infrastructura._01.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TipoDocumento> TiposDocumento { get; set; }
        public DbSet<Ciudad> Ciudades { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar configuraciones
            modelBuilder.ApplyConfiguration(new TipoDocumentoConfiguration());
            modelBuilder.ApplyConfiguration(new CiudadConfiguration());
            modelBuilder.ApplyConfiguration(new ClienteConfiguration());
            modelBuilder.ApplyConfiguration(new ProductoConfiguration());
            modelBuilder.ApplyConfiguration(new FacturaConfiguration());
            modelBuilder.ApplyConfiguration(new DetalleFacturaConfiguration());

            // Configurar esquemas
            modelBuilder.HasDefaultSchema("dbo");

            // Configurar índices adicionales
            ConfigurarIndices(modelBuilder);
        }

        private void ConfigurarIndices(ModelBuilder modelBuilder)
        {


            // Índice filtered para Clientes activos
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Activo)
                .HasFilter("[Activo] = 1");


            // Índice filtered para Facturas activas
            modelBuilder.Entity<Factura>()
                .HasIndex(f => f.Estado)
                .HasFilter("[Estado] = 'A'");
                
        }

        

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ActualizarAuditoria();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            ActualizarAuditoria();
            return base.SaveChanges();
        }

        private void ActualizarAuditoria()
        {
            var entries = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var now = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.FechaCreacion = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.FechaModificacion = now;
                }
            }
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await Database.BeginTransactionAsync();
        }
    }
}
