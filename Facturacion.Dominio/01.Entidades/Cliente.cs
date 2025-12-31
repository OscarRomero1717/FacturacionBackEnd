using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Dominio._01.Entidades
{
    public class Cliente : BaseEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;

        // Relaciones con tablas de lookup
        public int TipoDocumentoId { get; set; }
        public string Documento { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }

        // Ciudad como relación
        public int? CiudadId { get; set; }

        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public virtual TipoDocumento TipoDocumento { get; set; } = null!;
        public virtual Ciudad? Ciudad { get; set; }
        public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

        // Propiedades calculadas
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public int Edad => DateTime.Now.Year - FechaNacimiento.Year;
    }
}
