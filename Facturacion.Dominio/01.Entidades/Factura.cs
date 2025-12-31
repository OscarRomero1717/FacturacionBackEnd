namespace Facturacion.Dominio._01.Entidades
{
    public class Factura : BaseEntity
    {
        public string NumeroFactura { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "A"; // A=Activa, C=Cancelada, N=Anulada
        public string UsuarioCreacion { get; set; } = string.Empty;

        // Propiedades de navegación
        public virtual Cliente Cliente { get; set; } = null!;
        public virtual ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
    }
}
