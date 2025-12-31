using Facturacion.Aplicacion.Querys._03.Dto;
using Facturacion.Dominio._03.Dto;

namespace Facturacion.EventHandlers._03.Dto
{
   

    public class RespuestaCreFactura : RespuestaBase
    {
        public DtoFacturaCreacion FacturaDto { get; set; }

        public string MessageResponse { get; set; }
    }
}
