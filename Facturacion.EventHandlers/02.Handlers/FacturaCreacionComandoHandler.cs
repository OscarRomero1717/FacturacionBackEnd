using Facturacion.Dominio._02.Interfaces;
using Facturacion.EventHandlers._01.Comandos;
using Facturacion.EventHandlers._03.Dto;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Facturacion.EventHandlers._02.Handlers
{


    public class FacturaCreacionComandoHandler : IRequestHandler<FacturaCreacionComando, RespuestaCreFactura>
    {

        private readonly IFacturaRepository _facturaRepository;
        private readonly ILogger<FacturaUpdateComandoHandler> _logger;


        public FacturaCreacionComandoHandler(IFacturaRepository facturaRepository, ILogger<FacturaUpdateComandoHandler> logger)
        {
            _facturaRepository = facturaRepository; ;
            _logger = logger;
        }


        public Task<RespuestaCreFactura> Handle(FacturaCreacionComando request, CancellationToken cancellationToken)
        {
            RespuestaCreFactura respuesta= new RespuestaCreFactura();
            respuesta.Processed=false;

            try
            {
                var ol = _facturaRepository.CrearFactura(request.Factura);
                respuesta.FacturaDto= ol.Result;
                respuesta.Processed = true;
                respuesta.MessageResponse = "Creado Correctamente";
                return Task.FromResult(respuesta);
            }
            catch (Exception)
            {

                throw;
            }
           
            
        }
    }
}
