using Facturacion.Dominio._02.Interfaces;
using Facturacion.EventHandlers._01.Comandos;
using Facturacion.EventHandlers._03.Dto;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.EventHandlers._02.Handlers
{
   

    public class FacturaUpdateComandoHandler : IRequestHandler<FacturaUpdateComando, RespuestaCreFactura>
    {

        private readonly IFacturaRepository _facturaRepository;
        private readonly ILogger<FacturaUpdateComandoHandler> _logger;


        public FacturaUpdateComandoHandler(IFacturaRepository facturaRepository, ILogger<FacturaUpdateComandoHandler> logger)
        {
            _facturaRepository = facturaRepository;;
            _logger = logger;
        }

        public async Task<RespuestaCreFactura> Handle(FacturaUpdateComando request, CancellationToken cancellationToken)
        {
            RespuestaCreFactura response= new RespuestaCreFactura();
            response.Processed = false;

            try
            {
                var ok = _facturaRepository.ActualizarFactura(request.Factura, request.IdFactura);
                response.FacturaDto= ok.Result;
                response.Processed = true;
                response.MessageResponse = "Actualizado Correctamente";
                return await Task.FromResult( response);


            }
            catch (Exception ex)
            {

                throw;
            }

            
        }
    }
}
