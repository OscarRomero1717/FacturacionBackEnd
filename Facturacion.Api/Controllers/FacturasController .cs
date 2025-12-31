
using Facturacion.Aplicacion.Querys._03.Dto;
using Facturacion.Dominio._03.Dto;
using Facturacion.EventHandlers._01.Comandos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Facturacion.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FacturasController : ControllerBase
    {
        

        private readonly ILogger<FacturasController> _logger;
        private readonly IMediator _mediator;

        public FacturasController(ILogger<FacturasController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }


        [HttpGet("{pagina}/{tomar}")]
        public    async Task<IActionResult> ObtenerTodosFactura(int pagina,int tomar)
        {
            _logger.LogInformation("Solicitud para cosulta facturas todas las factura");
           

            if (pagina <= 0 || tomar <= 0)
            {
                return BadRequest(new { message = "Página y tomar deben ser mayores a 0" });
            }
            try
            {         

                var resultado = await _mediator.Send(new QueryObtenerFacturasPag { Pagina = pagina, Tomar = tomar });

                if (!resultado.Processed)
                {                    
                    return StatusCode(StatusCodes.Status500InternalServerError, resultado);
                }

                return StatusCode(StatusCodes.Status200OK, resultado);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar facturas pagina:{pagina} , tomar: {tomar}", pagina, tomar);

                var errorResponse = new RespObtenerFacturaPag
                {
                    Processed = false,
                    MessageResponse = "Ocurrió un error inesperado al consultar las facturas.",                                  
                };

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }



        [HttpPost]
        public async Task<IActionResult> CrearFactura([FromBody] FacturaCreacionComando comando)
        {

            try
            {
                _logger.LogInformation("Solicitud para crear un nuevo Factura: {Nombre}", comando.Factura.NumeroFactura);

                if (!ModelState.IsValid) return BadRequest(ModelState);
                var resultado = await _mediator.Send(comando);

                if (!resultado.Processed)
                {
                    _logger.LogError("Error al crear la Factura ");
                    return StatusCode(StatusCodes.Status500InternalServerError, resultado);
                }

                _logger.LogInformation("Factura creada correctamente");
                resultado.MessageResponse = "Factura creada correctamente";
                return StatusCode(StatusCodes.Status201Created, resultado);

               
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error CreateFactura al crear facturas");

                var errorResponse = new
                {
                    Processed = false,
                    Message = "Ocurrió un error interno al crear la factura.",
                   
                };

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }

        }





        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarFactura(int id, [FromBody] DtoFacturaCreacion command)
        {
            

            if (id != command.Id)
            {
                _logger.LogWarning("El id de la URL ({UrlId}) no coincide con el payload ({PayloadId})", id, command.Id);
                return BadRequest(new { message = "El id de la URL no coincide con el payload" });
            }


            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _logger.LogInformation("Solicitud de actualización para factura con ID {Id}", id);             

                var resultado = await _mediator.Send(new FacturaUpdateComando { IdFactura = id, Factura = command });

                if (!resultado.Processed)
                {
                    _logger.LogError("Error al actualizar la Factura con ID {Id}", id);
                    return StatusCode(StatusCodes.Status500InternalServerError, resultado);
                }

                _logger.LogInformation("Factura con ID {Id} actualizado correctamente", id);

                return StatusCode(StatusCodes.Status200OK, resultado);
            }
            catch (Exception ex)
            {
               
                _logger.LogError(ex, "Error UpdateFactura al actualizar facturas {Id}", id);

                var errorResponse = new
                {
                    Processed = false,
                    Message = "Ocurrió un error interno al actualizar la factura.",

                };
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }

           
        }


    }
}
