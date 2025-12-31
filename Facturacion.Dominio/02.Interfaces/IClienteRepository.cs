using Facturacion.Dominio._03.Dto;

namespace Facturacion.Dominio._02.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<DtoCliente>> ObtenerClientes();

    }
}
