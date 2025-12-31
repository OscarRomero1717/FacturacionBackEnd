using Facturacion.Comunes.Collection;
using Facturacion.Dominio._03.Dto;

namespace Facturacion.Aplicacion.Querys._03.Dto._01.ComandoResponse
{
    public class RespObtenerClientes : RespuestaBase
    {
        public List<DtoCliente> ListaClientes { get; set; }

        public string MessageResponse { get; set; }
    }
}
