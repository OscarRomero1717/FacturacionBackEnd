namespace Facturacion.Dominio._03.Dto
{
    public class DtoFactura
    {

        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } 
        public string UsuarioCreacion { get; set; } = string.Empty;       
        public List<DtoDetalleFactura> ListaDetalle {  get; set; }

        public DtoCliente DtoCliente { get; set; }  



    }
}
