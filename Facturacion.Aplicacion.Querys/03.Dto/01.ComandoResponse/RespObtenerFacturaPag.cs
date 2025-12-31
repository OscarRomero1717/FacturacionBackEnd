
using Facturacion.Comunes.Collection;
using Facturacion.Dominio._03.Dto;

namespace Facturacion.Aplicacion.Querys._03.Dto
{
    public class RespObtenerFacturaPag : RespuestaBase
    {

        public DataCollection<DtoFactura> listaFactura { get; set; }

        public string MessageResponse { get; set; }
    }
}
