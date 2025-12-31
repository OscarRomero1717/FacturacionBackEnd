using MediatR;


namespace Facturacion.Aplicacion.Querys._03.Dto

{
    public class QueryObtenerFacturasPag :  IRequest<RespObtenerFacturaPag>
    {
        public int Pagina { get; set; }

        public int Tomar { get; set; }  

    }
}
