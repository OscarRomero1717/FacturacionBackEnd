using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Dominio._01.Entidades
{
    public class TipoDocumento : BaseEntity
    {
        public string Codigo { get; set; } = string.Empty;  // CC, CE, NIT, PAS
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
