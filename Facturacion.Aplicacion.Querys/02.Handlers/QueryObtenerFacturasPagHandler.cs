using Facturacion.Aplicacion.Querys._03.Dto;
using Facturacion.Dominio._02.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Facturacion.Aplicacion.Querys._02.Handlers
{
    public class QueryObtenerFacturasPagHandler :IRequestHandler<QueryObtenerFacturasPag, RespObtenerFacturaPag>
    {

      
       private readonly IFacturaRepository _facturaRepository;
        private readonly ILogger<QueryObtenerFacturasPagHandler> _logger;


        public QueryObtenerFacturasPagHandler(IFacturaRepository facturaRepository, ILogger<QueryObtenerFacturasPagHandler> logger)
        {
            _facturaRepository= facturaRepository;
            _logger= logger;
        }

        public  async Task<RespObtenerFacturaPag> Handle(QueryObtenerFacturasPag request, CancellationToken cancellationToken)
        {
            RespObtenerFacturaPag response= new RespObtenerFacturaPag();
            response.Processed = false;
            try
            {

                var lista = await _facturaRepository.ObtenerFacturaPaginado(request.Pagina, request.Tomar);
                response.listaFactura = lista;
                response.Processed = true;

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

       

    }
}
