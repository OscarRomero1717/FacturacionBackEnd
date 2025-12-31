using Facturacion.Comunes.Collection;
using Facturacion.Comunes.Paginacion;
using Facturacion.Dominio._01.Entidades;
using Facturacion.Dominio._02.Interfaces;
using Facturacion.Dominio._03.Dto;
using Facturacion.Infrastructura._01.Data;
using Facturacion.Infrastructura._03.Repositorio;
using Facturacion.Infrastructura._03.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;




namespace Facturacion.Infrastructure.Repositories;

public class FacturaRepository : GenericRepository<Factura>, IFacturaRepository
{
    private readonly ILogger<FacturaRepository> _logger;
   
    public FacturaRepository(ApplicationDbContext context, ILogger<FacturaRepository> logger) : base(context)
    {
        _logger = logger;
     
    }
    
    public async Task<DataCollection<DtoFactura>> ObtenerFacturaPaginado(int pageNumber, int pageSize)
    {


        try
        {



            var query = await (from f in _context.Facturas
                               join c in _context.Clientes on f.ClienteId equals c.Id
                               join td in _context.TiposDocumento on c.TipoDocumentoId equals td.Id
                               join ci in _context.Ciudades on c.CiudadId equals ci.Id into ciudadJoin
                               from ci in ciudadJoin.DefaultIfEmpty() // LEFT JOIN
                               where f.Estado == "A" // Solo facturas activas
                               orderby f.FechaEmision descending
                               select new DtoFactura
                               {
                                   Id = f.Id,
                                   NumeroFactura = f.NumeroFactura,
                                   ClienteId = f.ClienteId,
                                   FechaEmision = f.FechaEmision,
                                   FechaVencimiento = f.FechaVencimiento,
                                   SubTotal = f.SubTotal,
                                   Impuesto = f.Impuesto,
                                   Total = f.Total,
                                   Estado = f.Estado,
                                   UsuarioCreacion = f.UsuarioCreacion,
                                   DtoCliente = new DtoCliente
                                   {
                                       Id = c.Id,                                       
                                       Nombre = c.Nombre+" "+ c.Apellido,
                                       
                                   },
                                   ListaDetalle = (from d in _context.DetallesFactura
                                                   join p in _context.Productos on d.ProductoId equals p.Id
                                                   where d.FacturaId == f.Id
                                                   select new DtoDetalleFactura
                                                   {
                                                       Id = d.Id,
                                                       FacturaId = d.FacturaId,
                                                       ProductoId = d.ProductoId,
                                                       Cantidad = d.Cantidad,
                                                       PrecioUnitario = d.PrecioUnitario,
                                                       PorcentajeDescuento = d.PorcentajeDescuento,
                                                       Descuento = d.Descuento,
                                                       SubTotal = d.SubTotal,
                                                       ImpuestoLinea = d.ImpuestoLinea,
                                                       TotalLinea = d.TotalLinea,
                                                       ProductoDto = new DtoProducto
                                                       {
                                                           Id = p.Id,
                                                           Codigo = p.Codigo,
                                                           Nombre = p.Nombre,
                                                           Descripcion = p.Descripcion,
                                                           Precio = p.Precio,


                                                       }
                                                   }).ToList()
                               }).ToListAsync();

            return await query.AsQueryable().GetPageAsync(pageNumber, pageSize);
        }
        catch (Exception ex)
        {

            _logger.LogError(ex, "Error al obtener facturas paginadas");
            throw;
        }


    }

   

    public async Task<DtoFacturaCreacion> ActualizarFactura(DtoFacturaCreacion factura, int idFactura)
    {
        try
        {
            var facturaBD = _context.Facturas.FirstOrDefault(f => f.Id == idFactura);

            facturaBD.NumeroFactura = factura.NumeroFactura;
            facturaBD.ClienteId = factura.ClienteId;
            facturaBD.FechaEmision = factura.FechaEmision;
            facturaBD.FechaVencimiento = factura.FechaVencimiento;
            facturaBD.SubTotal = factura.SubTotal;
            facturaBD.Impuesto = factura.Impuesto;
            facturaBD.Total = factura.Total;
            facturaBD.Estado = factura.Estado;
            facturaBD.UsuarioCreacion = factura.UsuarioCreacion;
            facturaBD.FechaModificacion = DateTime.Now;
            await UpdateAsync(facturaBD);


            return await Task.FromResult( factura);
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<DtoFacturaCreacion> CrearFactura(DtoFacturaCreacion factura)
    {
        try
        {
            Factura facturaBD = new Factura();  

            facturaBD.NumeroFactura = factura.NumeroFactura;
            facturaBD.ClienteId = factura.ClienteId;
            facturaBD.FechaEmision = factura.FechaEmision;
            facturaBD.FechaVencimiento = factura.FechaVencimiento;
            facturaBD.SubTotal = factura.SubTotal;
            facturaBD.Impuesto = factura.Impuesto;
            facturaBD.Total = factura.Total;
            facturaBD.Estado = factura.Estado;
            facturaBD.UsuarioCreacion = factura.UsuarioCreacion;
            facturaBD.FechaModificacion = DateTime.Now;
            await AddAsync2(facturaBD);


            return await Task.FromResult(factura);
        }
        catch (Exception)
        {

            throw;
        }
    }
}
