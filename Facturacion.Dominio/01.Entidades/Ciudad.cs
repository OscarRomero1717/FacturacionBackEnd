namespace Facturacion.Dominio._01.Entidades
{
    public class Ciudad : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Departamento { get; set; }
        public string? Pais { get; set; }
        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
