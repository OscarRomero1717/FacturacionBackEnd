using Facturacion.Aplicacion.Querys._01.Querys;
using Facturacion.Aplicacion.Querys._03.Dto._01.ComandoResponse;
using Facturacion.Dominio._02.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Facturacion.Aplicacion.Querys._02.Handlers
{
   

    public class QueryObtenerClientesHandler : IRequestHandler<QueryObtenerClientes, RespObtenerClientes>
    {


        private readonly IClienteRepository _clienteRepository;
        private readonly ILogger<QueryObtenerFacturasPagHandler> _logger;


        public QueryObtenerClientesHandler(IClienteRepository clienteRepository, ILogger<QueryObtenerFacturasPagHandler> logger)
        {
            _clienteRepository = clienteRepository;
            _logger = logger;
        }

        

        public async Task<RespObtenerClientes> Handle(QueryObtenerClientes request, CancellationToken cancellationToken)
        {
            RespObtenerClientes response = new RespObtenerClientes();
            response.Processed = false;
            try
            {

                var lista = await _clienteRepository.ObtenerClientes();
                response.ListaClientes = lista;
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
