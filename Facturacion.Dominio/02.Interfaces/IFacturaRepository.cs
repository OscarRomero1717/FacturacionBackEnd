using Facturacion.Comunes.Collection;
using Facturacion.Dominio._01.Entidades;
using Facturacion.Dominio._03.Dto;

namespace Facturacion.Dominio._02.Interfaces
{
   

    public interface IFacturaRepository : IRepository<Factura>
    {
              
        Task<DataCollection<DtoFactura>> ObtenerFacturaPaginado(int pageNumber, int pageSize);

        Task<DtoFacturaCreacion> ActualizarFactura(DtoFacturaCreacion factura, int idFactura);

        Task<DtoFacturaCreacion> CrearFactura(DtoFacturaCreacion factura);

    }
}
