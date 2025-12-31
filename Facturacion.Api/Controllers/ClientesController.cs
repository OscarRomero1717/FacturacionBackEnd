
using Facturacion.Aplicacion.Querys._01.Querys;
using Facturacion.Aplicacion.Querys._03.Dto;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Facturacion.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientesController : ControllerBase
    {


        private readonly ILogger<FacturasController> _logger;
        private readonly IMediator _mediator;

        public ClientesController(ILogger<FacturasController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }


        [HttpGet()]
        public async Task<IActionResult> ObtenerClientes()
        {
            _logger.LogInformation("Solicitud para cosulta clientes");           

            try
            {

                QueryObtenerClientes comando = new QueryObtenerClientes();
                var resultado = await _mediator.Send(comando);

                if (!resultado.Processed)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, resultado);
                }

                return StatusCode(StatusCodes.Status200OK, resultado);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar Clientes ");
                return StatusCode(StatusCodes.Status500InternalServerError, null);
            }
        }





    }
}
