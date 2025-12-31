using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Dominio._01.Entidades
{
    public class Producto : BaseEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int ExistenciaActual { get; set; } = 0;
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<DetalleFactura> DetallesFactura { get; set; } = new List<DetalleFactura>();
    }
}
