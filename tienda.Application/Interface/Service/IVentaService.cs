using tienda.Application.DTOs.Venta;
using tienda.Domain.Entities;

namespace tienda.Application.Interface.Service
{
    public interface IVentaService
    {
        Task<VentaDto?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<VentaDto>> ObtenerVentasAsync(
            int pagina,
            int tamano);

        Task<IEnumerable<VentaDto>> BuscarPorFechaAsync(
            DateOnly inicio,
            DateOnly fin);

        Task<IEnumerable<VentaDto>> ObtenerVentasPorUsuarioAsync(
            string usuarioId,
            int pagina,
            int tamano);

        Task<int> ContarAsync();

        Task<int> ContarBusquedaPorFechaAsync(
            DateOnly inicio,
            DateOnly fin);

        Task<int> ContarPorUsuarioAsync(string usuarioId);

        Task<Venta> CrearAsync(
            VentaCrearDto dto,
            string usuarioId);

        Task CambiarEstadoAsync(int id, string estado);
    }
}