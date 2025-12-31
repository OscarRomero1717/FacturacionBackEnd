namespace Facturacion.Dominio._03.Dto
{
    public class DtoProducto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }       
        public decimal Precio { get; set; }
    }
}
