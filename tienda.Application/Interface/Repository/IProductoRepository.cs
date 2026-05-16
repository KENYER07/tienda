using tienda.Domain.Entities;

namespace tienda.Application.Interface.Repository
{
    public interface IProductoRepository
    {
        Task<Producto?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<Producto>> ObtenerProductosAsync(int pagina, int tamano);

        Task<IEnumerable<Producto>> BuscarProductosAsync(string valor, int pagina, int tamano);

        Task<bool> ExisteNombreAsync(string nombreProducto);

        Task<int> ContarAsync();

        Task<int> ContarBusquedaAsync(string valor);

        Task CrearAsync(Producto producto);

        Task ActualizarAsync(Producto producto);

        Task MarcarComoModificadoAsync(Producto producto);

        Task CambiarEstadoAsync(Producto producto);
    }
}