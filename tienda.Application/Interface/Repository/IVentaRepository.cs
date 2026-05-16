using tienda.Domain.Entities;

namespace tienda.Application.Interface.Repository
{
    public interface IVentaRepository
    {
        Task<Venta?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<Venta>> ObtenerVentasAsync(int pagina, int tamano);

        Task<IEnumerable<Venta>> ObtenerVentasPorUsuarioAsync(string usuarioId, int pagina, int tamano);

        Task<IEnumerable<Venta>> BuscarPorFechaAsync(DateOnly inicio, DateOnly fin);

        Task<int> ContarAsync();

        Task<int> ContarPorUsuarioAsync(string usuarioId);

        Task<int> ContarBusquedaPorFechaAsync(DateOnly inicio, DateOnly fin);

        Task CrearAsync(Venta venta);

        Task CambiarEstadoAsync(Venta venta);
    }
}