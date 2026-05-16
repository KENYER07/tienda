using tienda.Application.DTOs.Producto;

namespace tienda.Application.Interface.Service
{
    public interface IProductoService
    {
        Task<ProductoDto?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<ProductoDto>> ObtenerProductosAsync(int pagina, int tamano);

        Task<IEnumerable<ProductoDto>> BuscarProductosAsync(string valor, int pagina, int tamano);

        Task<int> ContarAsync();

        Task<int> ContarBusquedaAsync(string valor);

        Task<ProductoDto> CrearAsync(ProductoCrearDto dto);

        Task<ProductoDto> ActualizarAsync(int id, ProductoEditarDto dto);

        Task CambiarEstadoAsync(int id, string estado);
    }
}