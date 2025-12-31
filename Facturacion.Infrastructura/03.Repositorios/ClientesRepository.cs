using Facturacion.Dominio._01.Entidades;
using Facturacion.Dominio._02.Interfaces;
using Facturacion.Dominio._03.Dto;
using Facturacion.Infrastructura._01.Data;
using Facturacion.Infrastructura._03.Repositorio;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Facturacion.Infrastructura._03.Repositorios
{
    public class ClientesRepository : GenericRepository<Cliente> , IClienteRepository
    {

        private readonly ILogger<ClientesRepository> _logger;


     

        public ClientesRepository(ApplicationDbContext context, ILogger<ClientesRepository> logger) : base(context)
        {
            _logger = logger;

        }

        public Task<List<DtoCliente>> ObtenerClientes()
        {
            List <DtoCliente>  listaCliente = new List<DtoCliente>();
            try
            {
                var query = (from c in _context.Clientes                           
                            select new DtoCliente
                            {
                                Id = c.Id,                                
                                Nombre = c.Nombre+ " " + c.Apellido,
                                
                            }).ToListAsync();
                return query;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
