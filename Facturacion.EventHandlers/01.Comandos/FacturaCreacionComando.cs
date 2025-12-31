using Facturacion.Dominio._03.Dto;
using Facturacion.EventHandlers._03.Dto;
using MediatR;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Facturacion.EventHandlers._01.Comandos
{
    public class FacturaCreacionComando : IRequest<RespuestaCreFactura>
    {


        public DtoFacturaCreacion Factura { get; set; }
    }

   
}
