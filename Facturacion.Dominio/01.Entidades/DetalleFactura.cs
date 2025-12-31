using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Dominio._01.Entidades
{
    public class DetalleFactura : BaseEntity
    {

        public long Id { get; set; }  
        public int FacturaId { get; set; }
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal Descuento { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ImpuestoLinea { get; set; }
        public decimal TotalLinea { get; set; }

        // Propiedades de navegación
        public virtual Factura Factura { get; set; } = null!;
        public virtual Producto Producto { get; set; } = null!;
    }
}
