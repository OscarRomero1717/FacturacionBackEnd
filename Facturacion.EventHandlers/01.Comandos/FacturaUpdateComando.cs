using Facturacion.Dominio._03.Dto;
using Facturacion.EventHandlers._03.Dto;
using MediatR;


namespace Facturacion.EventHandlers._01.Comandos
{

    public class FacturaUpdateComando : IRequest<RespuestaCreFactura>
    {
       

        public DtoFacturaCreacion Factura { get; set; }

        public int IdFactura { get; set; }
    }
}
