namespace Facturacion.Dominio._03.Dto
{
    public class DtoDetalleFactura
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
        public DtoProducto ProductoDto { get; set; }
    }
}
